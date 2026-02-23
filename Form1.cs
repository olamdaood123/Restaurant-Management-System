using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restaurant_Management_System
{
    public partial class Form1 : Form
    {
        public struct st_RestaurantInfo
        {
            public string Name;
            public string OrderDate;
        }
        st_RestaurantInfo Info;
        public Form1()
        {
            InitializeComponent();
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
        }

        private void bt_CalculateTotal_Click(object sender, EventArgs e)
        {
            double Total = 0;
            if (chb_Burger.Checked)
            {
                Total += Convert.ToDouble(chb_Burger.Tag) * (double)num_Burger.Value;
            }
            if (chb_Pizza.Checked)
            {
                Total += Convert.ToDouble(chb_Pizza.Tag) * (double)num_Pizza.Value;
            }
            if (chb_Shawarma.Checked)
            {
                Total += Convert.ToDouble(chb_Shawarma.Tag) * (double)num_Shawarma.Value;
            }
            if (chb_Fries.Checked)
            {
                Total += Convert.ToDouble(chb_Fries.Tag) * (double)num_Fries.Value;
            }
            if (chb_Drink.Checked)
            {
                Total += Convert.ToDouble(chb_Drink.Tag) * (double)num_Drink.Value;
            }
            if (rb_TackOut.Checked)
            {
                Total += Convert.ToDouble(rb_TackOut.Tag);
            }
            lb_CalculateTotal.Text = Total.ToString("0.00")+" $";
        }

        private void btn_NewOrder_Click(object sender, EventArgs e)
        {
           chb_Burger.Checked = false;
            chb_Pizza.Checked = false;
            chb_Shawarma.Checked=false;
            chb_Fries.Checked=false;
            chb_Drink.Checked=false;
            rb_TackOut.Checked=false;
            num_Burger.Value = 0;
            num_Pizza.Value = 0;
            num_Shawarma.Value = 0;
            num_Fries.Value = 0;
            num_Drink.Value = 0;   
            rb_TackOut.Checked=false;
            rb_EatIn.Checked=true;
            lb_CalculateTotal.Text = "0.00 $";
        }

        private void bt_Print_Click(object sender, EventArgs e)
        {
            rtb_Receipt.Clear();
            Info.Name = "Ola Restaurant";
            Info.OrderDate=DateTime.Now.ToString("g");
            rtb_Receipt.Text = Info.Name + "\n"+"Date : " + Info.OrderDate + "\n\n\n";
            if (chb_Burger.Checked)
            {
                rtb_Receipt.Text += "BURGER    x " + num_Burger.Value.ToString("0") + "\n";
            }
            if (chb_Pizza.Checked)
            {
                rtb_Receipt.Text += "PIZZA     x " + num_Pizza.Value.ToString("0")+ "\n";
            }
            if (chb_Shawarma.Checked)
            {
                rtb_Receipt.Text += "SHAWARMA  x " + num_Shawarma.Value.ToString("0") + "\n";
            }
            if (chb_Fries.Checked)
            {
                rtb_Receipt.Text += "FRIES     x " + num_Fries.Value.ToString("0") + "\n";
            }
            if (chb_Drink.Checked)
            {
                rtb_Receipt.Text += "DRINK     x " + num_Drink.Value.ToString("0") + "\n";
            }
            if (rb_TackOut.Checked)
            {
                rtb_Receipt.Text += "TAKE OUT  x " + Convert.ToString(rb_TackOut.Tag)+"$\n";
            }
            rtb_Receipt.Text += "\n\n TOTAL AMOUNT : " + lb_CalculateTotal.Text+" $ \n";

        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Parent==null)
            {
                txt_B_Name.Clear();
                return;
            }
            txt_B_Name.Text= e.Node.Text;

            if (e.Node.Tag != null)
            {
                numericUpDown1.Value = Convert.ToDecimal(e.Node.Tag);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
          
            if (string.IsNullOrWhiteSpace(txt_B_Name.Text)||numericUpDown1.Value<=0)
            {
                MessageBox.Show("Please enter Meal Name and Salary First!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.DoEvents();
            progressBar1.Visible = true;
            progressBar1.Value= 0;
            for (int i = 0; i <=100; i++)
            {
                progressBar1.Value = i;
                Application.DoEvents(); 
                System.Threading.Thread.Sleep(2);
               
            }
            treeView1.SelectedNode.Tag = numericUpDown1.Value;
            treeView1.SelectedNode.Text=txt_B_Name.Text+" _ "+numericUpDown1.Value.ToString();
            MessageBox.Show("Updated Successfully...", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
            progressBar1.Value = 0;
            progressBar1.Visible= false;
        }

        private void bt_CalculateTotal_Click_1(object sender, EventArgs e)
        {
            decimal Total = 0;
            if (chb_Burger.Checked)
            {
                decimal price = Convert.ToDecimal(treeView1.Nodes[0].Nodes[0].Tag);
                Total += price * num_Burger.Value;
            }
            if (chb_Pizza.Checked)
            {
                decimal Price = Convert.ToDecimal(treeView1.Nodes[0].Nodes[1].Tag);
                Total += Price * num_Pizza.Value;
            }
            if (chb_Shawarma.Checked)
            {
                decimal Price = Convert.ToDecimal(treeView1.Nodes[0].Nodes[2].Tag);
                Total += Price * num_Shawarma.Value;
            }
            if(chb_Fries.Checked)
            {
                decimal Price = Convert.ToDecimal(treeView1.Nodes[0].Nodes[3].Tag);
                Total += Price * num_Fries.Value;
            }
            if(chb_Shawarma.Checked)
            {
                decimal Price = Convert.ToDecimal(treeView1.Nodes[0].Nodes[4].Tag);
                Total += Price * num_Drink.Value;
            }
            lb_CalculateTotal.Text = Total.ToString() + " $ ";
        }

        private void bt_AddMails_Click(object sender, EventArgs e)
        {
            pan_AddNewMails.Visible = true;
            
        }

        private void bt_Save_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode != null && num_Salary.Value > 0)
            {
                TreeNode NewNode = new TreeNode(txt_box_MailName.Text);
                NewNode.Tag = num_Salary.Value;
                treeView1.SelectedNode.Nodes.Add(NewNode);
               
                txt_box_MailName.Clear();
                num_Salary.Value = 0;
                progressBar1.Visible = true;
                progressBar1.Value = 0;
                Application.DoEvents();
                for (int i= 0;i  <=100;i ++)
                {
                    progressBar1.Value = i;
                    System.Threading.Thread.Sleep(2);
                }
                MessageBox.Show("Saved Successfully", "Save",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                progressBar1.Visible=false;
            }
            else
            {
                MessageBox.Show("Please , Select a Category From The Mails Menue And Salary First!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            pan_AddNewMails.Visible = false;
        }

        private void bt_DeleteMails_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode != null && treeView1.SelectedNode.Level !=0)
            {
                treeView1.SelectedNode.Remove();
                progressBar1.Visible = true;
                Application.DoEvents();
                progressBar1.Value=0;
                for (int i = 0; i <=100; i++)
                {
                    progressBar1.Value=i;
                    System.Threading.Thread.Sleep(2);
                }
                progressBar1.Visible = false;
                MessageBox.Show("Deleted Successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                treeView1.SelectedNode=null;
            }
            else
            {
                MessageBox.Show("Please, Select An Item To Delete First !!");
            }
        }

        private void bt_Print_Click_1(object sender, EventArgs e)
        {
            Info.OrderDate = "OLA RESTURANT ";
            Info.OrderDate = DateTime.Now.ToString("dd/mm/yyyy hh:mm");
            string Bill = "WELCOME TO : " + Info.Name + "\n" + "DATE : " + Info.OrderDate + "\n";
            if (chb_Burger.Checked)
            {
                Bill += chb_Burger.Text + "  " + num_Burger.Value+"\n";
            }
            if (chb_Pizza.Checked)
            {
                Bill += chb_Pizza.Text + "  " + num_Pizza.Value + "\n";
            }
            if (chb_Shawarma.Checked)
            {
                Bill += chb_Shawarma.Text + "  " + num_Shawarma.Value + "\n";
            }
            if (chb_Fries.Checked)
            {
                Bill += chb_Fries.Text + "  " + num_Fries.Value + "\n";
            }
            if (chb_Drink.Checked)
            {
                Bill += chb_Drink.Text + "  " + num_Drink.Value + "\n";
            }
            if (rb_TackOut.Checked)
            {
                Bill += rb_TackOut.Text + "  " + rb_TackOut.Tag.ToString() + "$\n";
            }
            Bill += "\n\nTotal Amount : " + lb_CalculateTotal.Text+"$\n";
            rtb_Receipt.Text= Bill;
        }
    }
}
