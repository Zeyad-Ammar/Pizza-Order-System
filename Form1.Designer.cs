namespace PizaaProject
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.RBSmallSize = new System.Windows.Forms.RadioButton();
            this.RBMediumSize = new System.Windows.Forms.RadioButton();
            this.RBLargeSize = new System.Windows.Forms.RadioButton();
            this.GBSize = new System.Windows.Forms.GroupBox();
            this.GBToppinggs = new System.Windows.Forms.GroupBox();
            this.CHKGreenPeppers = new System.Windows.Forms.CheckBox();
            this.CHKOlives = new System.Windows.Forms.CheckBox();
            this.CHKOnion = new System.Windows.Forms.CheckBox();
            this.CHKTomatoes = new System.Windows.Forms.CheckBox();
            this.CHKMushrooms = new System.Windows.Forms.CheckBox();
            this.CHKExtraChees = new System.Windows.Forms.CheckBox();
            this.GBCrust = new System.Windows.Forms.GroupBox();
            this.RBThinkCrust = new System.Windows.Forms.RadioButton();
            this.RBThinCrust = new System.Windows.Forms.RadioButton();
            this.GBWhereToEat = new System.Windows.Forms.GroupBox();
            this.RBTakeOut = new System.Windows.Forms.RadioButton();
            this.RBEatIn = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.LBSize = new System.Windows.Forms.Label();
            this.LBToppings = new System.Windows.Forms.Label();
            this.LBCrustType = new System.Windows.Forms.Label();
            this.LBWhereToEate = new System.Windows.Forms.Label();
            this.LBTotalPrice = new System.Windows.Forms.Label();
            this.GBOrderSummary = new System.Windows.Forms.GroupBox();
            this.LBTotalPriceValue = new System.Windows.Forms.Label();
            this.LBWhereToEatValue = new System.Windows.Forms.Label();
            this.LBCrustTypeValue = new System.Windows.Forms.Label();
            this.LBToppingsValue = new System.Windows.Forms.Label();
            this.LBSizeValue = new System.Windows.Forms.Label();
            this.BTNOrderPizza = new System.Windows.Forms.Button();
            this.BTNResetForm = new System.Windows.Forms.Button();
            this.LBDollarSign = new System.Windows.Forms.Label();
            this.GBSize.SuspendLayout();
            this.GBToppinggs.SuspendLayout();
            this.GBCrust.SuspendLayout();
            this.GBWhereToEat.SuspendLayout();
            this.GBOrderSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // RBSmallSize
            // 
            this.RBSmallSize.AutoSize = true;
            this.RBSmallSize.Location = new System.Drawing.Point(18, 29);
            this.RBSmallSize.Name = "RBSmallSize";
            this.RBSmallSize.Size = new System.Drawing.Size(77, 24);
            this.RBSmallSize.TabIndex = 0;
            this.RBSmallSize.Text = "Small";
            this.RBSmallSize.UseVisualStyleBackColor = true;
            this.RBSmallSize.CheckedChanged += new System.EventHandler(this.RBSmallSize_CheckedChanged);
            // 
            // RBMediumSize
            // 
            this.RBMediumSize.AutoSize = true;
            this.RBMediumSize.Location = new System.Drawing.Point(18, 71);
            this.RBMediumSize.Name = "RBMediumSize";
            this.RBMediumSize.Size = new System.Drawing.Size(95, 24);
            this.RBMediumSize.TabIndex = 1;
            this.RBMediumSize.Text = "Medium";
            this.RBMediumSize.UseVisualStyleBackColor = true;
            this.RBMediumSize.CheckedChanged += new System.EventHandler(this.RBMediumSize_CheckedChanged);
            // 
            // RBLargeSize
            // 
            this.RBLargeSize.AutoSize = true;
            this.RBLargeSize.Location = new System.Drawing.Point(18, 113);
            this.RBLargeSize.Name = "RBLargeSize";
            this.RBLargeSize.Size = new System.Drawing.Size(78, 24);
            this.RBLargeSize.TabIndex = 2;
            this.RBLargeSize.TabStop = true;
            this.RBLargeSize.Text = "Large";
            this.RBLargeSize.UseVisualStyleBackColor = true;
            this.RBLargeSize.CheckedChanged += new System.EventHandler(this.RBLargeSize_CheckedChanged);
            // 
            // GBSize
            // 
            this.GBSize.Controls.Add(this.RBSmallSize);
            this.GBSize.Controls.Add(this.RBMediumSize);
            this.GBSize.Controls.Add(this.RBLargeSize);
            this.GBSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GBSize.Location = new System.Drawing.Point(30, 100);
            this.GBSize.Name = "GBSize";
            this.GBSize.Size = new System.Drawing.Size(200, 193);
            this.GBSize.TabIndex = 13;
            this.GBSize.TabStop = false;
            this.GBSize.Text = "Size";
            // 
            // GBToppinggs
            // 
            this.GBToppinggs.Controls.Add(this.CHKGreenPeppers);
            this.GBToppinggs.Controls.Add(this.CHKOlives);
            this.GBToppinggs.Controls.Add(this.CHKOnion);
            this.GBToppinggs.Controls.Add(this.CHKTomatoes);
            this.GBToppinggs.Controls.Add(this.CHKMushrooms);
            this.GBToppinggs.Controls.Add(this.CHKExtraChees);
            this.GBToppinggs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GBToppinggs.Location = new System.Drawing.Point(268, 100);
            this.GBToppinggs.Name = "GBToppinggs";
            this.GBToppinggs.Size = new System.Drawing.Size(370, 193);
            this.GBToppinggs.TabIndex = 14;
            this.GBToppinggs.TabStop = false;
            this.GBToppinggs.Text = "Toppings";
            // 
            // CHKGreenPeppers
            // 
            this.CHKGreenPeppers.AutoSize = true;
            this.CHKGreenPeppers.Location = new System.Drawing.Point(177, 99);
            this.CHKGreenPeppers.Name = "CHKGreenPeppers";
            this.CHKGreenPeppers.Size = new System.Drawing.Size(157, 24);
            this.CHKGreenPeppers.TabIndex = 18;
            this.CHKGreenPeppers.Text = "Green Peppers";
            this.CHKGreenPeppers.UseVisualStyleBackColor = true;
            this.CHKGreenPeppers.CheckedChanged += new System.EventHandler(this.CHKBreenPeppers_CheckedChanged);
            // 
            // CHKOlives
            // 
            this.CHKOlives.AutoSize = true;
            this.CHKOlives.Location = new System.Drawing.Point(177, 63);
            this.CHKOlives.Name = "CHKOlives";
            this.CHKOlives.Size = new System.Drawing.Size(84, 24);
            this.CHKOlives.TabIndex = 17;
            this.CHKOlives.Text = "Olives";
            this.CHKOlives.UseVisualStyleBackColor = true;
            this.CHKOlives.CheckedChanged += new System.EventHandler(this.CHKOlives_CheckedChanged);
            // 
            // CHKOnion
            // 
            this.CHKOnion.AutoSize = true;
            this.CHKOnion.Location = new System.Drawing.Point(177, 27);
            this.CHKOnion.Name = "CHKOnion";
            this.CHKOnion.Size = new System.Drawing.Size(80, 24);
            this.CHKOnion.TabIndex = 16;
            this.CHKOnion.Text = "Onion";
            this.CHKOnion.UseVisualStyleBackColor = true;
            this.CHKOnion.CheckedChanged += new System.EventHandler(this.CHKOnion_CheckedChanged);
            // 
            // CHKTomatoes
            // 
            this.CHKTomatoes.AutoSize = true;
            this.CHKTomatoes.Location = new System.Drawing.Point(6, 99);
            this.CHKTomatoes.Name = "CHKTomatoes";
            this.CHKTomatoes.Size = new System.Drawing.Size(113, 24);
            this.CHKTomatoes.TabIndex = 15;
            this.CHKTomatoes.Text = "Tomatoes";
            this.CHKTomatoes.UseVisualStyleBackColor = true;
            this.CHKTomatoes.CheckedChanged += new System.EventHandler(this.CHKTomatoes_CheckedChanged);
            // 
            // CHKMushrooms
            // 
            this.CHKMushrooms.AutoSize = true;
            this.CHKMushrooms.Location = new System.Drawing.Point(6, 63);
            this.CHKMushrooms.Name = "CHKMushrooms";
            this.CHKMushrooms.Size = new System.Drawing.Size(128, 24);
            this.CHKMushrooms.TabIndex = 14;
            this.CHKMushrooms.Text = "Mushrooms";
            this.CHKMushrooms.UseVisualStyleBackColor = true;
            this.CHKMushrooms.CheckedChanged += new System.EventHandler(this.CHKMushrooms_CheckedChanged);
            // 
            // CHKExtraChees
            // 
            this.CHKExtraChees.AutoSize = true;
            this.CHKExtraChees.Location = new System.Drawing.Point(6, 27);
            this.CHKExtraChees.Name = "CHKExtraChees";
            this.CHKExtraChees.Size = new System.Drawing.Size(134, 24);
            this.CHKExtraChees.TabIndex = 13;
            this.CHKExtraChees.Text = "Extra Chees";
            this.CHKExtraChees.UseVisualStyleBackColor = true;
            this.CHKExtraChees.CheckedChanged += new System.EventHandler(this.CHKExtraChees_CheckedChanged);
            // 
            // GBCrust
            // 
            this.GBCrust.Controls.Add(this.RBThinkCrust);
            this.GBCrust.Controls.Add(this.RBThinCrust);
            this.GBCrust.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GBCrust.Location = new System.Drawing.Point(30, 365);
            this.GBCrust.Name = "GBCrust";
            this.GBCrust.Size = new System.Drawing.Size(200, 100);
            this.GBCrust.TabIndex = 15;
            this.GBCrust.TabStop = false;
            this.GBCrust.Text = "Crust Type";
            this.GBCrust.Enter += new System.EventHandler(this.GBCrust_Enter);
            // 
            // RBThinkCrust
            // 
            this.RBThinkCrust.AutoSize = true;
            this.RBThinkCrust.Location = new System.Drawing.Point(49, 60);
            this.RBThinkCrust.Name = "RBThinkCrust";
            this.RBThinkCrust.Size = new System.Drawing.Size(127, 24);
            this.RBThinkCrust.TabIndex = 6;
            this.RBThinkCrust.Text = "Think Crust";
            this.RBThinkCrust.UseVisualStyleBackColor = true;
            this.RBThinkCrust.CheckedChanged += new System.EventHandler(this.RBThinkCrust_CheckedChanged);
            // 
            // RBThinCrust
            // 
            this.RBThinCrust.AutoSize = true;
            this.RBThinCrust.Checked = true;
            this.RBThinCrust.Location = new System.Drawing.Point(49, 20);
            this.RBThinCrust.Name = "RBThinCrust";
            this.RBThinCrust.Size = new System.Drawing.Size(118, 24);
            this.RBThinCrust.TabIndex = 5;
            this.RBThinCrust.TabStop = true;
            this.RBThinCrust.Text = "Thin Crust";
            this.RBThinCrust.UseVisualStyleBackColor = true;
            this.RBThinCrust.CheckedChanged += new System.EventHandler(this.RBThinCrust_CheckedChanged);
            // 
            // GBWhereToEat
            // 
            this.GBWhereToEat.Controls.Add(this.RBTakeOut);
            this.GBWhereToEat.Controls.Add(this.RBEatIn);
            this.GBWhereToEat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GBWhereToEat.Location = new System.Drawing.Point(283, 365);
            this.GBWhereToEat.Name = "GBWhereToEat";
            this.GBWhereToEat.Size = new System.Drawing.Size(302, 100);
            this.GBWhereToEat.TabIndex = 16;
            this.GBWhereToEat.TabStop = false;
            this.GBWhereToEat.Text = "Where To Eat ?";
            // 
            // RBTakeOut
            // 
            this.RBTakeOut.AutoSize = true;
            this.RBTakeOut.Checked = true;
            this.RBTakeOut.Location = new System.Drawing.Point(170, 40);
            this.RBTakeOut.Name = "RBTakeOut";
            this.RBTakeOut.Size = new System.Drawing.Size(106, 24);
            this.RBTakeOut.TabIndex = 8;
            this.RBTakeOut.TabStop = true;
            this.RBTakeOut.Text = "Take Out";
            this.RBTakeOut.UseVisualStyleBackColor = true;
            this.RBTakeOut.CheckedChanged += new System.EventHandler(this.RBTakeOut_CheckedChanged);
            // 
            // RBEatIn
            // 
            this.RBEatIn.AutoSize = true;
            this.RBEatIn.Location = new System.Drawing.Point(29, 40);
            this.RBEatIn.Name = "RBEatIn";
            this.RBEatIn.Size = new System.Drawing.Size(79, 24);
            this.RBEatIn.TabIndex = 7;
            this.RBEatIn.Text = "Eat in";
            this.RBEatIn.UseVisualStyleBackColor = true;
            this.RBEatIn.CheckedChanged += new System.EventHandler(this.RBEatIn_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Showcard Gothic", 40F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(298, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(643, 83);
            this.label1.TabIndex = 17;
            this.label1.Text = "MAKE YOUR PIZZA";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // LBSize
            // 
            this.LBSize.AutoSize = true;
            this.LBSize.Location = new System.Drawing.Point(35, 28);
            this.LBSize.Name = "LBSize";
            this.LBSize.Size = new System.Drawing.Size(52, 20);
            this.LBSize.TabIndex = 18;
            this.LBSize.Text = "Size:";
            // 
            // LBToppings
            // 
            this.LBToppings.AutoSize = true;
            this.LBToppings.Location = new System.Drawing.Point(35, 76);
            this.LBToppings.Name = "LBToppings";
            this.LBToppings.Size = new System.Drawing.Size(91, 20);
            this.LBToppings.TabIndex = 19;
            this.LBToppings.Text = "Toppings:";
            this.LBToppings.Click += new System.EventHandler(this.LBToppings_Click);
            // 
            // LBCrustType
            // 
            this.LBCrustType.AutoSize = true;
            this.LBCrustType.Location = new System.Drawing.Point(35, 145);
            this.LBCrustType.Name = "LBCrustType";
            this.LBCrustType.Size = new System.Drawing.Size(107, 20);
            this.LBCrustType.TabIndex = 20;
            this.LBCrustType.Text = "Crust Type:";
            this.LBCrustType.Click += new System.EventHandler(this.LBCrustType_Click);
            // 
            // LBWhereToEate
            // 
            this.LBWhereToEate.AutoSize = true;
            this.LBWhereToEate.Location = new System.Drawing.Point(35, 193);
            this.LBWhereToEate.Name = "LBWhereToEate";
            this.LBWhereToEate.Size = new System.Drawing.Size(125, 20);
            this.LBWhereToEate.TabIndex = 21;
            this.LBWhereToEate.Text = "Where to Eat:";
            // 
            // LBTotalPrice
            // 
            this.LBTotalPrice.AutoSize = true;
            this.LBTotalPrice.Location = new System.Drawing.Point(35, 241);
            this.LBTotalPrice.Name = "LBTotalPrice";
            this.LBTotalPrice.Size = new System.Drawing.Size(107, 20);
            this.LBTotalPrice.TabIndex = 22;
            this.LBTotalPrice.Text = "Total Price:";
            this.LBTotalPrice.Click += new System.EventHandler(this.LBTotalPrice_Click);
            // 
            // GBOrderSummary
            // 
            this.GBOrderSummary.Controls.Add(this.LBDollarSign);
            this.GBOrderSummary.Controls.Add(this.LBTotalPriceValue);
            this.GBOrderSummary.Controls.Add(this.LBWhereToEatValue);
            this.GBOrderSummary.Controls.Add(this.LBCrustTypeValue);
            this.GBOrderSummary.Controls.Add(this.LBToppingsValue);
            this.GBOrderSummary.Controls.Add(this.LBSizeValue);
            this.GBOrderSummary.Controls.Add(this.LBSize);
            this.GBOrderSummary.Controls.Add(this.LBTotalPrice);
            this.GBOrderSummary.Controls.Add(this.LBToppings);
            this.GBOrderSummary.Controls.Add(this.LBWhereToEate);
            this.GBOrderSummary.Controls.Add(this.LBCrustType);
            this.GBOrderSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GBOrderSummary.Location = new System.Drawing.Point(676, 100);
            this.GBOrderSummary.Name = "GBOrderSummary";
            this.GBOrderSummary.Size = new System.Drawing.Size(454, 365);
            this.GBOrderSummary.TabIndex = 0;
            this.GBOrderSummary.TabStop = false;
            this.GBOrderSummary.Text = "Order Summary";
            this.GBOrderSummary.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // LBTotalPriceValue
            // 
            this.LBTotalPriceValue.AutoSize = true;
            this.LBTotalPriceValue.Font = new System.Drawing.Font("Snap ITC", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBTotalPriceValue.ForeColor = System.Drawing.Color.Green;
            this.LBTotalPriceValue.Location = new System.Drawing.Point(141, 283);
            this.LBTotalPriceValue.Name = "LBTotalPriceValue";
            this.LBTotalPriceValue.Size = new System.Drawing.Size(70, 64);
            this.LBTotalPriceValue.TabIndex = 27;
            this.LBTotalPriceValue.Text = "0";
            // 
            // LBWhereToEatValue
            // 
            this.LBWhereToEatValue.AutoSize = true;
            this.LBWhereToEatValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBWhereToEatValue.Location = new System.Drawing.Point(167, 193);
            this.LBWhereToEatValue.Name = "LBWhereToEatValue";
            this.LBWhereToEatValue.Size = new System.Drawing.Size(0, 20);
            this.LBWhereToEatValue.TabIndex = 26;
            // 
            // LBCrustTypeValue
            // 
            this.LBCrustTypeValue.AutoSize = true;
            this.LBCrustTypeValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBCrustTypeValue.Location = new System.Drawing.Point(148, 145);
            this.LBCrustTypeValue.Name = "LBCrustTypeValue";
            this.LBCrustTypeValue.Size = new System.Drawing.Size(0, 20);
            this.LBCrustTypeValue.TabIndex = 25;
            this.LBCrustTypeValue.Click += new System.EventHandler(this.LBCrustTypeValue_Click);
            // 
            // LBToppingsValue
            // 
            this.LBToppingsValue.AutoSize = true;
            this.LBToppingsValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBToppingsValue.Location = new System.Drawing.Point(87, 107);
            this.LBToppingsValue.Name = "LBToppingsValue";
            this.LBToppingsValue.Size = new System.Drawing.Size(0, 16);
            this.LBToppingsValue.TabIndex = 24;
            // 
            // LBSizeValue
            // 
            this.LBSizeValue.AutoSize = true;
            this.LBSizeValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBSizeValue.Location = new System.Drawing.Point(101, 28);
            this.LBSizeValue.Name = "LBSizeValue";
            this.LBSizeValue.Size = new System.Drawing.Size(0, 20);
            this.LBSizeValue.TabIndex = 23;
            // 
            // BTNOrderPizza
            // 
            this.BTNOrderPizza.Location = new System.Drawing.Point(289, 496);
            this.BTNOrderPizza.Name = "BTNOrderPizza";
            this.BTNOrderPizza.Size = new System.Drawing.Size(127, 47);
            this.BTNOrderPizza.TabIndex = 18;
            this.BTNOrderPizza.Text = "Order Pizza";
            this.BTNOrderPizza.UseVisualStyleBackColor = true;
            this.BTNOrderPizza.Click += new System.EventHandler(this.BTNOrderPizza_Click);
            // 
            // BTNResetForm
            // 
            this.BTNResetForm.Location = new System.Drawing.Point(503, 496);
            this.BTNResetForm.Name = "BTNResetForm";
            this.BTNResetForm.Size = new System.Drawing.Size(127, 47);
            this.BTNResetForm.TabIndex = 19;
            this.BTNResetForm.Text = "Reset Form";
            this.BTNResetForm.UseVisualStyleBackColor = true;
            this.BTNResetForm.Click += new System.EventHandler(this.BTNResetForm_Click);
            // 
            // LBDollarSign
            // 
            this.LBDollarSign.AutoSize = true;
            this.LBDollarSign.Font = new System.Drawing.Font("Snap ITC", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBDollarSign.ForeColor = System.Drawing.Color.Green;
            this.LBDollarSign.Location = new System.Drawing.Point(79, 283);
            this.LBDollarSign.Name = "LBDollarSign";
            this.LBDollarSign.Size = new System.Drawing.Size(68, 64);
            this.LBDollarSign.TabIndex = 28;
            this.LBDollarSign.Text = "$";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Orange;
            this.ClientSize = new System.Drawing.Size(1262, 577);
            this.Controls.Add(this.BTNResetForm);
            this.Controls.Add(this.BTNOrderPizza);
            this.Controls.Add(this.GBOrderSummary);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.GBWhereToEat);
            this.Controls.Add(this.GBCrust);
            this.Controls.Add(this.GBToppinggs);
            this.Controls.Add(this.GBSize);
            this.Name = "Form1";
            this.Text = "Pizza Order System";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.GBSize.ResumeLayout(false);
            this.GBSize.PerformLayout();
            this.GBToppinggs.ResumeLayout(false);
            this.GBToppinggs.PerformLayout();
            this.GBCrust.ResumeLayout(false);
            this.GBCrust.PerformLayout();
            this.GBWhereToEat.ResumeLayout(false);
            this.GBWhereToEat.PerformLayout();
            this.GBOrderSummary.ResumeLayout(false);
            this.GBOrderSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton RBSmallSize;
        private System.Windows.Forms.RadioButton RBMediumSize;
        private System.Windows.Forms.RadioButton RBLargeSize;
        private System.Windows.Forms.GroupBox GBSize;
        private System.Windows.Forms.GroupBox GBToppinggs;
        private System.Windows.Forms.CheckBox CHKGreenPeppers;
        private System.Windows.Forms.CheckBox CHKOlives;
        private System.Windows.Forms.CheckBox CHKOnion;
        private System.Windows.Forms.CheckBox CHKTomatoes;
        private System.Windows.Forms.CheckBox CHKMushrooms;
        private System.Windows.Forms.CheckBox CHKExtraChees;
        private System.Windows.Forms.GroupBox GBCrust;
        private System.Windows.Forms.RadioButton RBThinkCrust;
        private System.Windows.Forms.RadioButton RBThinCrust;
        private System.Windows.Forms.GroupBox GBWhereToEat;
        private System.Windows.Forms.RadioButton RBTakeOut;
        private System.Windows.Forms.RadioButton RBEatIn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LBSize;
        private System.Windows.Forms.Label LBToppings;
        private System.Windows.Forms.Label LBCrustType;
        private System.Windows.Forms.Label LBWhereToEate;
        private System.Windows.Forms.Label LBTotalPrice;
        private System.Windows.Forms.GroupBox GBOrderSummary;
        private System.Windows.Forms.Label LBToppingsValue;
        private System.Windows.Forms.Label LBSizeValue;
        private System.Windows.Forms.Label LBTotalPriceValue;
        private System.Windows.Forms.Label LBWhereToEatValue;
        private System.Windows.Forms.Label LBCrustTypeValue;
        private System.Windows.Forms.Button BTNOrderPizza;
        private System.Windows.Forms.Button BTNResetForm;
        private System.Windows.Forms.Label LBDollarSign;
    }
}

