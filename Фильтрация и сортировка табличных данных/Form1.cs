using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Фильтрация_и_сортировка_табличных_данных.model;

namespace YourProjectName
{
    public partial class Form1 : Form
    {
        private ModelEF db = new ModelEF();
        private List<Pavilion> pavilions = new List<Pavilion>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            LoadData();

            comboBoxFilter.Items.AddRange(new string[] { "Свободен", "Занят", "Ремонт" });
        }

        private void LoadData()
        {
            pavilions = db.Pavilion.ToList();
            pavilionDataGridView.DataSource = pavilions; 
        }

        private void FilterData()
        {
            var filtered = pavilions.Where(p => p.Status.Contains(comboBoxFilter.Text)).ToList();
            pavilionDataGridView.DataSource = filtered;
        }

        private void SearchData()
        {
            var searchText = textBoxSearch.Text.ToLower();
            var searched = pavilions.Where(p =>
                p.Num_pav.ToLower().Contains(searchText) || 
                p.Floor.ToString().Contains(searchText) ||
                p.Status.ToLower().Contains(searchText) ||
                p.Square.ToString().Contains(searchText) ||
                p.Cost_meter.ToString().Contains(searchText)
            ).ToList();
            pavilionDataGridView.DataSource = searched;
        }

        private void textBoxSearch_TextChanged_1(object sender, EventArgs e)
        {
            SearchData();
        }

        private void comboBoxFilter_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            FilterData();
        }

        private void checkBoxSort_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBoxSort.Checked)
            {
                var sorted = pavilions.OrderByDescending(p => p.Status).ToList();
                pavilionDataGridView.DataSource = sorted;
            }
            else
            {

                LoadData();
            }
        }
    }
}