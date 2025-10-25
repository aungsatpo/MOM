using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Globalization;




namespace MOM
{
    public partial class TopupLoan : Form
    {
        Loan_Manager loanMgr;
        Customer_Manager customerMgr;
        RATE_provider rateProvider;

        LOAN_provider loanProvider;
        CUSTOMER_provider customerProvider;

        List<Customer> customers;

        MOMDataSet.LOANRow loanRow;

        //public TopupLoan()
        //{
        //    InitializeComponent();
        //    customerMgr = new Customer_Manager();
        //    loanMgr = new Loan_Manager();
        //    rateProvider = new RATE_provider();
        //    loanProvider = new LOAN_provider();
        //    customerProvider = new CUSTOMER_provider();
        
        //    txtLoanRate.Text = rateProvider.getCurrentRate().ToString();
        //}

        public TopupLoan()
        {
            InitializeComponent();
            customerMgr = new Customer_Manager();
            loanMgr = new Loan_Manager();
            rateProvider = new RATE_provider();
            loanProvider = new LOAN_provider();
            customerProvider = new CUSTOMER_provider();
        }

        public TopupLoan(MOMDataSet.LOANRow row)
        {
            InitializeComponent();
            loanRow = row;
            customerMgr = new Customer_Manager();
            loanMgr = new Loan_Manager();
            rateProvider = new RATE_provider();
            loanProvider = new LOAN_provider();
            customerProvider = new CUSTOMER_provider();

            //customers = customerMgr.getAllCustomer();
            //loadCustomer();
            customers = customerMgr.getAllCustomer();
            txtCustNo.Text = row.CUST_NO.ToString();

            txtLoanRate.Text = row.LOAN_RATE.ToString();
            txtCustomer.Text = customerProvider.getCustomerName(row.CUST_NO);

            txtLoanNumber.Text = row.LOAN_NO.ToString();
            txtLoanAmount.Text = Common.decimal2string(row.LOAN_AMOUNT);
            txtItemName.Text = row.ITEM_NAME + " + ";
            txtItemName.Focus();
            txtItemName.Select(txtItemName.Text.Length, 0);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Common.lockButton(sender);
            string strItemName = txtItemName.Text.Trim();
            string strLoanAmount = txtLoanAmount.Text.Trim();
            string strLoanRate = txtLoanRate.Text.Trim();
            string strStartDate = dtpStartDate.Text;
            string strCustomerName = txtCustomer.Text;
            string strRemarks = txtRemark.Text.Trim();

            if (strItemName == string.Empty || strItemName == null)
            {
                txtItemName.Focus();
            }
            else if (strLoanAmount == string.Empty || strLoanAmount == null)
            {
                txtLoanAmount.Focus();            
            }
            else if (strLoanRate == string.Empty || strLoanRate == null)
            {
                txtLoanRate.Focus();
            }
            else
            {

                //MOMDataSet.TOPUP_LOANSDataTable dataTable = new MOMDataSet.TOPUP_LOANSDataTable();
                //MOMDataSet.TOPUP_LOANSRow row = dataTable.NewTOPUP_LOANSRow();

                //row.LOAN_NO = loanRow.LOAN_NO;
                //row.ITEM_NAME = strItemName;
                //row.LOAN_AMOUNT = Decimal.Parse(strLoanAmount, NumberStyles.Currency, null);
                //row.LOAN_RATE = Double.Parse(strLoanRate);
                //row.START_DATE = dtpStartDate.Value;
                //row.CREATE_DT = DateTime.Now;
                //row.UPDATE_DT = DateTime.Now;

                //string result = loanProvider.addTopupLoan(row);

                //if (result.Equals(Messages.topuploan_add_success))
                //{
                //    MessageBox.Show(result);
                //    this.Close();
                //}
                //else MessageBox.Show(result);
            }
            Common.unlockButton(sender);
        }

     

        

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtLoanAmount_Leave(object sender, EventArgs e)
        {
            double amount = 0.0d;
            if (Double.TryParse(txtLoanAmount.Text, NumberStyles.Currency, null, out amount))
            {
                txtLoanAmount.Text = Common.double2string(amount);
            }
            else
            {
                txtLoanAmount.Text = "";
            }
        }

        private void TopupLoan_Load(object sender, EventArgs e)
        {
            
        }

    }
}
