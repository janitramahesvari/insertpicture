using System.Data.SqlClient;

namespace insertpicture
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=JANITRA-PC;Initial Catalog=insertpicture;Integrated Security=True;TrustServerCertificate=True");
        SqlCommand cmd;
        private void btnclose_Click(object sender, EventArgs e)
        {
            {
                DialogResult dialogResult = MessageBox.Show("Yakin Ingin Keluar?", "Pesan", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    Close();
                }
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txttitle.Text = "";
            pictureBox1.Image = null;
        }

        private void btnupload_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Select image (*.Jpg; *.png; *.Gif) | *.Jpg; *.png; *.Gif ";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
            }
        }

        private void btninsert_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand("Insert Into InsertPicture(nameImage, Image1) VALUES(@nameImage, @image1)", con);
            cmd.Parameters.AddWithValue("@nameimage", txttitle.Text);
            MemoryStream memstr = new MemoryStream();
            pictureBox1.Image.Save(memstr, pictureBox1.Image.RawFormat);
            cmd.Parameters.AddWithValue("@image1", memstr.ToArray());
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Data Inserted Succesfully");
        }
    }
}
