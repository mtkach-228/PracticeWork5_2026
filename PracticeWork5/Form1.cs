using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PracticeWork5
{
    public partial class Form1 : Form
    {
        List<string> photoPaths = new List<string>();
        int currentPhotoIndex = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoadCoffee_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Зображення|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog1.Multiselect = false;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBoxCoffee.Image = Image.FromFile(openFileDialog1.FileName);
            }
        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                listBoxFiles.Items.Clear();
                string selectedPath = folderBrowserDialog1.SelectedPath;

                string[] files = Directory.GetFiles(selectedPath);
                foreach (string file in files)
                {
                    listBoxFiles.Items.Add(Path.GetFileName(file));
                }
            }
        }

        private void btnSelectPhotos_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Зображення|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog1.Multiselect = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                listBoxPhotos.Items.Clear();
                photoPaths.Clear();

                foreach (string fileName in openFileDialog1.FileNames)
                {
                    photoPaths.Add(fileName);
                    listBoxPhotos.Items.Add(Path.GetFileName(fileName));
                }

                if (photoPaths.Count > 0)
                {
                    currentPhotoIndex = 0;
                    ShowPhotoInSlideshow();
                }
            }
        }

        private void listBoxPhotos_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedIndex = listBoxPhotos.SelectedIndex;
            if (selectedIndex >= 0 && selectedIndex < photoPaths.Count)
            {
                pictureBoxViewer.Image = Image.FromFile(photoPaths[selectedIndex]);
            }
        }

        private void ShowPhotoInSlideshow()
        {
            if (photoPaths.Count > 0)
            {
                pictureBoxSlide.Image = Image.FromFile(photoPaths[currentPhotoIndex]);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (photoPaths.Count > 0)
            {
                currentPhotoIndex++;
                if (currentPhotoIndex >= photoPaths.Count) currentPhotoIndex = 0;
                ShowPhotoInSlideshow();
            }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (photoPaths.Count > 0)
            {
                currentPhotoIndex--;
                if (currentPhotoIndex < 0) currentPhotoIndex = photoPaths.Count - 1;
                ShowPhotoInSlideshow();
            }
        }

        private void btnRotate_Click(object sender, EventArgs e)
        {
            if (pictureBoxSlide.Image != null)
            {
                pictureBoxSlide.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                pictureBoxSlide.Refresh();
            }
        }
    }
}