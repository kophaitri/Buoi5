using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buoi_5_word
{
    public partial class Form1 : Form
    {
        private bool isFileSaved = true;
        
        private string currentFilePath = "";
        public Form1()
        {
            InitializeComponent();
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            richTextBox1.SelectionChanged += richTextBox1_SelectionChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            foreach (System.Drawing.FontFamily font in System.Drawing.FontFamily.Families)
            {
                cbFont.Items.Add(font.Name);
            }

            
            int[] sizes = new int[] { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in sizes)
            {
                cbSize.Items.Add(size.ToString());
            }

            
            cbFont.Text = "Tahoma";
            cbSize.Text = "14";
            richTextBox1.Font = new System.Drawing.Font("Tahoma", 14);

            
            openFileDialog1.Filter = "RTF Files (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            saveFileDialog1.Filter = "RTF Files (*.rtf)|*.rtf";
            saveFileDialog1.DefaultExt = "rtf";

            
        }

        
        

        
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            isFileSaved = false;
            
        }
        private bool SaveFile()
        {
            
            if (string.IsNullOrEmpty(currentFilePath))
            {
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveFileDialog1.FileName;
                }
                else
                {
                    return false; 
                }
            }

           
            try
            {
                
                richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                isFileSaved = true;
                MessageBox.Show("Lưu văn bản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu tập tin: " + ex.Message, "Lỗi");
                return false;
            }
        }
        private void menuSave_Click(object sender, EventArgs e)
        {
            SaveFile();
        }
        private void NewFile()
        {
            if (!isFileSaved)
            {
                DialogResult result = MessageBox.Show("Bạn có muốn lưu thay đổi hiện tại không?", "Lưu tập tin", MessageBoxButtons.YesNoCancel);
                if (result == DialogResult.Yes)
                {
                    if (!SaveFile()) return; 
                }
                else if (result == DialogResult.Cancel)
                {
                    return; 
                }
            }

            
            richTextBox1.Clear();
            cbFont.Text = "Tahoma"; 
            cbSize.Text = "14";
            richTextBox1.Font = new System.Drawing.Font("Tahoma", 14);

            currentFilePath = "";
            isFileSaved = true;
        }
        private void menuNew_Click(object sender, EventArgs e)
        {
            NewFile();
        }
        private void OpenFile()
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = openFileDialog1.FileName;
                    currentFilePath = filePath;

                    
                    if (Path.GetExtension(filePath).ToLower() == ".rtf")
                    {
                        richTextBox1.LoadFile(filePath, RichTextBoxStreamType.RichText);
                    }
                    else 
                    {
                        richTextBox1.LoadFile(filePath, RichTextBoxStreamType.PlainText);
                    }

                    isFileSaved = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể mở tập tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void menuOpen_Click(object sender, EventArgs e)
        {
            OpenFile();
        }

        private void menuFormat_Click(object sender, EventArgs e)
        {
            
            fontDialog1.ShowColor = true;
            fontDialog1.ShowApply = true;
            fontDialog1.ShowEffects = true;
            fontDialog1.ShowHelp = true;

            
            fontDialog1.Font = richTextBox1.SelectionFont ?? richTextBox1.Font;
            fontDialog1.Color = richTextBox1.SelectionColor;

            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                
                richTextBox1.SelectionFont = fontDialog1.Font;
                richTextBox1.SelectionColor = fontDialog1.Color;
            }

        }
        private void ToggleFontStyle(FontStyle style)
        {
            System.Drawing.Font currentFont = richTextBox1.SelectionFont ?? richTextBox1.Font;

            
            System.Drawing.FontStyle newStyle = currentFont.Style ^ style;

            
            richTextBox1.SelectionFont = new System.Drawing.Font(
                currentFont.FontFamily,
                currentFont.Size,
                newStyle
            );
        }
        private void btnBold_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Bold);
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Italic);
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Underline);
        }

        private void cbFont_TextChanged(object sender, EventArgs e)
        {
            try
            {
                
                System.Drawing.Font currentFont = richTextBox1.SelectionFont ?? richTextBox1.Font;

               
                richTextBox1.SelectionFont = new System.Drawing.Font(cbFont.Text, currentFont.Size, currentFont.Style);
            }
            catch {  }
        }

        private void cbSize_TextChanged(object sender, EventArgs e)
        {
            try
            {
                float newSize = float.Parse(cbSize.Text);
                
                System.Drawing.Font currentFont = richTextBox1.SelectionFont ?? richTextBox1.Font;

                
                richTextBox1.SelectionFont = new System.Drawing.Font(currentFont.FontFamily, newSize, currentFont.Style);
            }
            catch {  }
        }

        private void richTextBox1_SelectionChanged(object sender, EventArgs e)
        {
            
            System.Drawing.Font font = richTextBox1.SelectionFont ?? richTextBox1.Font;

            
            cbFont.Text = font.FontFamily.Name;
            cbSize.Text = font.Size.ToString();

            
            btnBold.Checked = font.Bold;
            btnItalic.Checked = font.Italic;
            btnUnderline.Checked = font.Underline;
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isFileSaved)
            {
                DialogResult result = MessageBox.Show("Bạn có muốn lưu thay đổi hiện tại không?", "Thoát ứng dụng", MessageBoxButtons.YesNoCancel);
                if (result == DialogResult.Yes)
                {
                    if (!SaveFile())
                    {
                        e.Cancel = true;
                    }
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true; 
                }
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            NewFile();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFile();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFile();
        }
    }
}
