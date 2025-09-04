using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace Filmu_Sarasas
{
    public partial class FilmuSarasas : Form
    {
        int titleEditIndex = 0;
        bool changed = false;

        public FilmuSarasas()
        {
            InitializeComponent();
            loadList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtInput.TextLength <= 100)
            {
                string movieTitle = txtInput.Text;
                if (!String.IsNullOrWhiteSpace(movieTitle)) //Check if string is null, empty or white space only
                {
                    if (!checkList(movieTitle)) //Check if the string matches any strings in the list
                    {
                        listMovies.Items.Add(movieTitle); // Add string to the list
                        saveList();
                        txtInput.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Movie is already on the list!");
                    }

                }//end of null check
                else
                {
                    MessageBox.Show("Please provide a movie title!");
                }

            }//end of length check if
            else
            {
                MessageBox.Show("Movie name can not exceed 100 characters!");
            }
        }//End of btnAdd

        //Save changes made to the title
        private void btnSave_Click(object sender, EventArgs e)
        {
            string newTitle = txtInput.Text;
            if (!String.IsNullOrWhiteSpace(newTitle) && !checkList(newTitle))
            {
                panelSave.Visible = false;
                listMovies.Items.RemoveAt(titleEditIndex);
                listMovies.Items.Insert(titleEditIndex, txtInput.Text);
                changed = true;
                txtInput.Text = "";
            }
            else
            {
                if (String.IsNullOrWhiteSpace(newTitle))
                {
                    MessageBox.Show("Please provide a movie title!");
                }
                else
                {
                    MessageBox.Show("Movie title already exists!");
                }
            }
        }//End of btnSave

        private void btnCancel_Click(object sender, EventArgs e)
        {
            panelSave.Visible = false;
            txtInput.Text = "";
        }//End of cancel

        private void btnRemove_Click(object sender, EventArgs e)
        {
            string removeTitle = listMovies.Items[listMovies.SelectedIndex].ToString();
            DialogResult userChoice = MessageBox.Show("Are you sure you want to remove '" + removeTitle + "' ?", "Remove warning!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (userChoice == DialogResult.Yes)
            {
                listMovies.Items.RemoveAt(listMovies.SelectedIndex);
                changed = true;
            }
        }//End of btnRemove

        private void btnEdit_Click(object sender, EventArgs e)
        {
            panelSave.Visible = true;
            titleEditIndex = listMovies.SelectedIndex;
            txtInput.Text = listMovies.Items[titleEditIndex].ToString();
        }//End of btnEdit

        private void btnPlay_Click(object sender, EventArgs e)
        {
            try
            {
                int movieIndex = listMovies.SelectedIndex;
                string txtToClip = listMovies.Items[movieIndex].ToString();
                Clipboard.SetText(txtToClip);
                string url = "http://watchfreemovies.unblocked2.bz/";
                Process.Start(url);
            }
            catch
            {
                MessageBox.Show("Please select a movie!");
            }
        }//End of btnPlay

        private void btnSaveList_Click(object sender, EventArgs e)
        {
            saveList();
            changed = false;
        }//End of btnSaveList

        //Check if provided string exists in the list
        public bool checkList(string arg1)
        {
            bool match = false;

            foreach (object item in listMovies.Items)
            {
                if (item.ToString() == arg1)
                {
                    match = true;
                }
            }
            return match;
        }

        //create a file with all the items on the list
        private void saveList()
        {
            try
            {
                StreamWriter list = new StreamWriter("list.txt");
                foreach (string title in listMovies.Items)
                {
                    list.WriteLine(title);
                }
                list.Close();
            }
            catch
            {
                MessageBox.Show("Failed to save list");
            }
        }

        //load file with the list
        private void loadList()
        {
            try
            {
                string line;
                StreamReader list = new StreamReader("list.txt");
                while ((line = list.ReadLine()) != null)
                {
                    if (!String.IsNullOrWhiteSpace(line))
                    {
                        listMovies.Items.Add(line);
                    }
                }
                list.Close();
            }
            catch
            {
                MessageBox.Show("No previous lists have been found!");
            }
        }

        //ask user to save changes before exiting
        private void exitHandler(object sender, EventArgs e)
        {
            if(changed==true)
            {
                if (MessageBox.Show("Would you like to save made changes", "Found list changes!",
         MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    saveList();
                }
            }
        }
    }//End of class
}//End of namespace
