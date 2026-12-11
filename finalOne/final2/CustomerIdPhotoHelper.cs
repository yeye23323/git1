using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace test1
{
    public static class CustomerIdPhotoHelper
    {
        public static byte[] LoadAndCompressImage(string filePath)
        {
            using (Image src = Image.FromFile(filePath))
            {
                const int maxDim = 1400;
                int w = src.Width;
                int h = src.Height;
                if (w > maxDim || h > maxDim)
                {
                    double ratio = Math.Min((double)maxDim / w, (double)maxDim / h);
                    w = Math.Max(1, (int)Math.Round(w * ratio));
                    h = Math.Max(1, (int)Math.Round(h * ratio));
                }

                using (Bitmap bmp = new Bitmap(w, h))
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.White);
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = SmoothingMode.HighQuality;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.DrawImage(src, 0, 0, w, h);
                    }

                    using (MemoryStream ms = new MemoryStream())
                    {
                        ImageCodecInfo jpgEncoder = ImageCodecInfo.GetImageDecoders()
                            .FirstOrDefault(c => c.FormatID == ImageFormat.Jpeg.Guid);
                        if (jpgEncoder != null)
                        {
                            using (EncoderParameters ep = new EncoderParameters(1))
                            using (EncoderParameter q = new EncoderParameter(Encoder.Quality, 85L))
                            {
                                ep.Param[0] = q;
                                bmp.Save(ms, jpgEncoder, ep);
                            }
                        }
                        else
                        {
                            bmp.Save(ms, ImageFormat.Jpeg);
                        }
                        return ms.ToArray();
                    }
                }
            }
        }

        public static Image BytesToImage(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            try
            {
                using (MemoryStream ms = new MemoryStream(bytes))
                using (Image img = Image.FromStream(ms))
                {
                    return new Bitmap(img);
                }
            }
            catch
            {
                return null;
            }
        }

        public static int CountPhotos(byte[] front, byte[] back)
        {
            int c = 0;
            if (front != null && front.Length > 0) c++;
            if (back != null && back.Length > 0) c++;
            return c;
        }

        public static string BuildIdSummary(string idType, byte[] front, byte[] back, string existingFallback = null)
        {
            bool hasFront = front != null && front.Length > 0;
            bool hasBack = back != null && back.Length > 0;
            string cleanType = string.IsNullOrWhiteSpace(idType) || idType.StartsWith("--") ? "" : idType.Trim();

            string photoNote = "";
            if (hasFront && hasBack) photoNote = "Front & Back Photos";
            else if (hasFront) photoNote = "Front Photo Only";
            else if (hasBack) photoNote = "Back Photo Only";

            if (!string.IsNullOrEmpty(cleanType) && !string.IsNullOrEmpty(photoNote))
                return $"{cleanType} ({photoNote})";
            if (!string.IsNullOrEmpty(photoNote))
                return photoNote;
            if (!string.IsNullOrEmpty(cleanType))
                return cleanType;
            return string.IsNullOrWhiteSpace(existingFallback) ? "" : existingFallback.Trim();
        }

        public static string GetUploadButtonText(byte[] front, byte[] back, bool readOnly = false)
        {
            int count = CountPhotos(front, back);
            if (readOnly)
                return count > 0 ? $"View ID Photos ({count}/2)" : "No ID Photos";
            if (count == 2) return "ID Photos (2/2 Attached)";
            if (count == 1) return "ID Photos (1/2 Attached)";
            return "Attach ID (Front & Back)";
        }

        public static bool ShowUploadOrEditDialog(
            IWin32Window owner,
            string headerTitle,
            string subInfo,
            ref byte[] frontBytes,
            ref byte[] backBytes,
            bool allowEdit)
        {
            byte[] workingFront = frontBytes != null ? (byte[])frontBytes.Clone() : null;
            byte[] workingBack = backBytes != null ? (byte[])backBytes.Clone() : null;

            using (Form dlg = new Form())
            {
                dlg.Text = string.IsNullOrWhiteSpace(headerTitle) ? "Customer Valid ID Photos (Front & Back)" : headerTitle;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.Size = new Size(880, 540);
                dlg.MinimumSize = new Size(760, 480);
                dlg.BackColor = Color.FromArgb(240, 244, 250);
                dlg.Font = new Font("Segoe UI", 9.25F);

                Panel topBar = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(16, 10, 16, 8) };
                UiStyleHelper.ApplyCardBorder(topBar);
                Label lblHead = new Label
                {
                    Text = string.IsNullOrWhiteSpace(headerTitle) ? "Valid ID Verification Photos" : headerTitle,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    ForeColor = UiStyleHelper.BrandBlue,
                    Location = new Point(16, 8),
                    AutoSize = true,
                    UseMnemonic = false
                };
                Label lblSub = new Label
                {
                    Text = string.IsNullOrWhiteSpace(subInfo)
                        ? "Upload or inspect clear photos of both the Front and Back of the customer's Valid ID. Click any image to zoom."
                        : subInfo,
                    ForeColor = Color.DimGray,
                    Location = new Point(16, 32),
                    AutoSize = true,
                    UseMnemonic = false
                };
                topBar.Controls.Add(lblHead);
                topBar.Controls.Add(lblSub);

                TableLayoutPanel tlp = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 1,
                    Padding = new Padding(14)
                };
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

                PictureBox picFront = null;
                PictureBox picBack = null;
                Label lblFrontEmpty = null;
                Label lblBackEmpty = null;

                Action<PictureBox, Label, byte[]> bindPreview = (pb, emptyLbl, bytes) =>
                {
                    Image old = pb.Image;
                    pb.Image = BytesToImage(bytes);
                    old?.Dispose();
                    emptyLbl.Visible = pb.Image == null;
                };

                Func<string, bool, Action<byte[]>, Func<byte[]>, Panel> buildSideCard = (sideTitle, isFront, setter, getter) =>
                {
                    Panel card = new Panel
                    {
                        Dock = DockStyle.Fill,
                        BackColor = Color.White,
                        Padding = new Padding(12),
                        Margin = new Padding(isFront ? 0 : 7, 0, isFront ? 7 : 0, 0)
                    };
                    UiStyleHelper.ApplyCardBorder(card);

                    Label lblSide = new Label
                    {
                        Text = sideTitle,
                        Dock = DockStyle.Top,
                        Height = 26,
                        Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                        ForeColor = UiStyleHelper.BrandBlue
                    };

                    Panel frame = new Panel
                    {
                        Dock = DockStyle.Fill,
                        BackColor = Color.FromArgb(248, 250, 252),
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    PictureBox pb = new PictureBox
                    {
                        Dock = DockStyle.Fill,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Cursor = Cursors.Hand
                    };

                    Label empty = new Label
                    {
                        Text = "No photo attached\n(Supported: JPG, PNG, BMP)",
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        ForeColor = Color.Gray
                    };

                    pb.Click += (s, ev) =>
                    {
                        if (pb.Image != null)
                            ShowZoomImage(dlg, sideTitle, getter());
                    };

                    if (isFront) { picFront = pb; lblFrontEmpty = empty; }
                    else { picBack = pb; lblBackEmpty = empty; }

                    frame.Controls.Add(pb);
                    frame.Controls.Add(empty);
                    empty.BringToFront();

                    FlowLayoutPanel flpBtns = new FlowLayoutPanel
                    {
                        Dock = DockStyle.Bottom,
                        Height = 42,
                        Padding = new Padding(0, 8, 0, 0),
                        Visible = allowEdit
                    };

                    Button btnBrowse = new Button
                    {
                        Text = "Upload Photo...",
                        Size = new Size(135, 32),
                        BackColor = UiStyleHelper.BrandBlue,
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                        Cursor = Cursors.Hand
                    };
                    btnBrowse.FlatAppearance.BorderSize = 0;
                    btnBrowse.Click += (s, ev) =>
                    {
                        using (OpenFileDialog ofd = new OpenFileDialog())
                        {
                            ofd.Title = "Select " + sideTitle;
                            ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                            if (ofd.ShowDialog(dlg) == DialogResult.OK)
                            {
                                try
                                {
                                    byte[] compressed = LoadAndCompressImage(ofd.FileName);
                                    setter(compressed);
                                    bindPreview(pb, empty, compressed);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("Could not load image: " + ex.Message, "Invalid Image", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                        }
                    };

                    Button btnClear = new Button
                    {
                        Text = "Remove",
                        Size = new Size(90, 32),
                        Margin = new Padding(8, 0, 0, 0),
                        Cursor = Cursors.Hand
                    };
                    btnClear.Click += (s, ev) =>
                    {
                        setter(null);
                        bindPreview(pb, empty, null);
                    };

                    flpBtns.Controls.Add(btnBrowse);
                    flpBtns.Controls.Add(btnClear);

                    card.Controls.Add(frame);
                    card.Controls.Add(flpBtns);
                    card.Controls.Add(lblSide);
                    return card;
                };

                tlp.Controls.Add(buildSideCard("Front Side of Valid ID", true, b => workingFront = b, () => workingFront), 0, 0);
                tlp.Controls.Add(buildSideCard("Back Side of Valid ID", false, b => workingBack = b, () => workingBack), 1, 0);

                bindPreview(picFront, lblFrontEmpty, workingFront);
                bindPreview(picBack, lblBackEmpty, workingBack);

                Panel bottomBar = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = Color.White };
                UiStyleHelper.ApplyCardBorder(bottomBar);
                FlowLayoutPanel flpBottom = new FlowLayoutPanel
                {
                    Dock = DockStyle.Right,
                    FlowDirection = FlowDirection.RightToLeft,
                    AutoSize = true,
                    Padding = new Padding(0, 11, 14, 10)
                };

                Button btnPrimary = new Button
                {
                    Text = allowEdit ? "Save ID Photos" : "Close",
                    Size = new Size(135, 34),
                    BackColor = UiStyleHelper.BrandBlue,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                    DialogResult = allowEdit ? DialogResult.OK : DialogResult.Cancel,
                    Cursor = Cursors.Hand
                };
                btnPrimary.FlatAppearance.BorderSize = 0;
                flpBottom.Controls.Add(btnPrimary);

                if (allowEdit)
                {
                    Button btnCancel = new Button
                    {
                        Text = "Cancel",
                        Size = new Size(95, 34),
                        Margin = new Padding(0, 0, 8, 0),
                        DialogResult = DialogResult.Cancel,
                        Cursor = Cursors.Hand
                    };
                    flpBottom.Controls.Add(btnCancel);
                }

                bottomBar.Controls.Add(flpBottom);

                dlg.Controls.Add(tlp);
                dlg.Controls.Add(bottomBar);
                dlg.Controls.Add(topBar);
                dlg.FormClosed += (s, ev) =>
                {
                    picFront?.Image?.Dispose();
                    picBack?.Image?.Dispose();
                };

                if (dlg.ShowDialog(owner) == DialogResult.OK && allowEdit)
                {
                    frontBytes = workingFront;
                    backBytes = workingBack;
                    return true;
                }
                return false;
            }
        }

        private static void ShowZoomImage(IWin32Window owner, string title, byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return;
            using (Form z = new Form())
            {
                z.Text = title + " — Full View";
                z.StartPosition = FormStartPosition.CenterParent;
                z.Size = new Size(920, 640);
                z.BackColor = Color.FromArgb(20, 24, 32);
                PictureBox pb = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = BytesToImage(bytes)
                };
                z.Controls.Add(pb);
                z.FormClosed += (s, e) => pb.Image?.Dispose();
                z.ShowDialog(owner);
            }
        }

        public static void ShowCustomerIdByCustomerId(IWin32Window owner, int customerId)
        {
            if (customerId <= 0)
            {
                MessageBox.Show("Please select a row first.", "Select Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ShowCustomerIdInternal(owner, "WHERE CustomerID = @Key", customerId);
        }

        public static void ShowCustomerIdByContractId(IWin32Window owner, int contractId)
        {
            if (contractId <= 0)
            {
                MessageBox.Show("Please select a contract row first.", "Select Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ShowCustomerIdInternal(owner, "WHERE CustomerID = (SELECT TOP 1 CustomerID FROM SalesContracts WHERE ContractID = @Key)", contractId);
        }

        private static void ShowCustomerIdInternal(IWin32Window owner, string whereClause, int keyId)
        {
            try
            {
                DatabaseHelper.EnsureEnterpriseSchema();
                string fullName = "";
                string phone = "";
                string email = "";
                string idType = "";
                string idInfo = "";
                byte[] front = null;
                byte[] back = null;

                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = $@"SELECT FullName, ContactNumber, ISNULL(Email, '') AS Email,
                                           ISNULL(ValidIDType, '') AS ValidIDType,
                                           ISNULL(ValidIDInfo, '') AS ValidIDInfo,
                                           ValidIDFront, ValidIDBack
                                    FROM dbo.Customers {whereClause}";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Key", keyId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (!r.Read())
                            {
                                MessageBox.Show("Customer record not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            fullName = r["FullName"]?.ToString() ?? "";
                            phone = r["ContactNumber"]?.ToString() ?? "";
                            email = r["Email"]?.ToString() ?? "";
                            idType = r["ValidIDType"]?.ToString() ?? "";
                            idInfo = r["ValidIDInfo"]?.ToString() ?? "";
                            front = r["ValidIDFront"] == DBNull.Value ? null : (byte[])r["ValidIDFront"];
                            back = r["ValidIDBack"] == DBNull.Value ? null : (byte[])r["ValidIDBack"];
                        }
                    }
                }

                string title = $"Valid ID — {fullName}";
                string idDisplay = !string.IsNullOrWhiteSpace(idType) ? idType : (!string.IsNullOrWhiteSpace(idInfo) ? idInfo : "Not specified");
                string emailPart = string.IsNullOrWhiteSpace(email) ? "" : $"  |  Email: {email}";
                string sub = $"ID Type/Info: {idDisplay}  |  Phone: {phone}{emailPart}";

                ShowUploadOrEditDialog(owner, title, sub, ref front, ref back, allowEdit: false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load customer ID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
