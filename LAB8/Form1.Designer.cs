namespace LAB8
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelDraw;
        private System.Windows.Forms.ComboBox comboBoxBaseColor;
        private System.Windows.Forms.CheckBox checkBoxColor;
        private System.Windows.Forms.ComboBox comboBoxDecorColor;
        private System.Windows.Forms.CheckBox checkBoxShape;
        private System.Windows.Forms.ComboBox comboBoxShape;
        private System.Windows.Forms.CheckBox checkBoxBlink;
        private System.Windows.Forms.ComboBox comboBoxBlink;
        private System.Windows.Forms.Button btnAddBulb;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox textBoxInfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelPower;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.Timer timer1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelDraw = new System.Windows.Forms.Panel();
            this.comboBoxBaseColor = new System.Windows.Forms.ComboBox();
            this.checkBoxColor = new System.Windows.Forms.CheckBox();
            this.comboBoxDecorColor = new System.Windows.Forms.ComboBox();
            this.checkBoxShape = new System.Windows.Forms.CheckBox();
            this.comboBoxShape = new System.Windows.Forms.ComboBox();
            this.checkBoxBlink = new System.Windows.Forms.CheckBox();
            this.comboBoxBlink = new System.Windows.Forms.ComboBox();
            this.btnAddBulb = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.textBoxInfo = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.labelPower = new System.Windows.Forms.Label();
            this.labelPrice = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // panelDraw
            // 
            this.panelDraw.BackColor = System.Drawing.Color.White;
            this.panelDraw.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDraw.Location = new System.Drawing.Point(12, 12);
            this.panelDraw.Name = "panelDraw";
            this.panelDraw.Size = new System.Drawing.Size(860, 220);
            this.panelDraw.TabIndex = 0;
            this.panelDraw.Paint += new System.Windows.Forms.PaintEventHandler(this.panelDraw_Paint);
            // 
            // comboBoxBaseColor
            // 
            this.comboBoxBaseColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxBaseColor.FormattingEnabled = true;
            this.comboBoxBaseColor.Items.AddRange(new object[] {
            "red",
            "blue",
            "green",
            "yellow",
            "purple"});
            this.comboBoxBaseColor.Location = new System.Drawing.Point(24, 278);
            this.comboBoxBaseColor.Name = "comboBoxBaseColor";
            this.comboBoxBaseColor.Size = new System.Drawing.Size(140, 24);
            this.comboBoxBaseColor.TabIndex = 1;
            // 
            // checkBoxColor
            // 
            this.checkBoxColor.AutoSize = true;
            this.checkBoxColor.Location = new System.Drawing.Point(24, 323);
            this.checkBoxColor.Name = "checkBoxColor";
            this.checkBoxColor.Size = new System.Drawing.Size(127, 20);
            this.checkBoxColor.TabIndex = 2;
            this.checkBoxColor.Text = "ColorDecorator";
            this.checkBoxColor.UseVisualStyleBackColor = true;
            // 
            // comboBoxDecorColor
            // 
            this.comboBoxDecorColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDecorColor.FormattingEnabled = true;
            this.comboBoxDecorColor.Items.AddRange(new object[] {
            "red",
            "blue",
            "green",
            "yellow",
            "purple",
            "white"});
            this.comboBoxDecorColor.Location = new System.Drawing.Point(170, 321);
            this.comboBoxDecorColor.Name = "comboBoxDecorColor";
            this.comboBoxDecorColor.Size = new System.Drawing.Size(130, 24);
            this.comboBoxDecorColor.TabIndex = 3;
            // 
            // checkBoxShape
            // 
            this.checkBoxShape.AutoSize = true;
            this.checkBoxShape.Location = new System.Drawing.Point(24, 361);
            this.checkBoxShape.Name = "checkBoxShape";
            this.checkBoxShape.Size = new System.Drawing.Size(133, 20);
            this.checkBoxShape.TabIndex = 4;
            this.checkBoxShape.Text = "ShapeDecorator";
            this.checkBoxShape.UseVisualStyleBackColor = true;
            // 
            // comboBoxShape
            // 
            this.comboBoxShape.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxShape.FormattingEnabled = true;
            this.comboBoxShape.Items.AddRange(new object[] {
            "ROUND",
            "CANDLE",
            "STAR",
            "ICICLE",
            "BALL"});
            this.comboBoxShape.Location = new System.Drawing.Point(170, 359);
            this.comboBoxShape.Name = "comboBoxShape";
            this.comboBoxShape.Size = new System.Drawing.Size(130, 24);
            this.comboBoxShape.TabIndex = 5;
            // 
            // checkBoxBlink
            // 
            this.checkBoxBlink.AutoSize = true;
            this.checkBoxBlink.Location = new System.Drawing.Point(24, 400);
            this.checkBoxBlink.Name = "checkBoxBlink";
            this.checkBoxBlink.Size = new System.Drawing.Size(128, 20);
            this.checkBoxBlink.TabIndex = 6;
            this.checkBoxBlink.Text = "BlinkDecorator";
            this.checkBoxBlink.UseVisualStyleBackColor = true;
            // 
            // comboBoxBlink
            // 
            this.comboBoxBlink.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxBlink.FormattingEnabled = true;
            this.comboBoxBlink.Items.AddRange(new object[] {
            "STEADY",
            "BLINK",
            "FADE",
            "STROBE"});
            this.comboBoxBlink.Location = new System.Drawing.Point(170, 398);
            this.comboBoxBlink.Name = "comboBoxBlink";
            this.comboBoxBlink.Size = new System.Drawing.Size(130, 24);
            this.comboBoxBlink.TabIndex = 7;
            // 
            // btnAddBulb
            // 
            this.btnAddBulb.Location = new System.Drawing.Point(335, 278);
            this.btnAddBulb.Name = "btnAddBulb";
            this.btnAddBulb.Size = new System.Drawing.Size(165, 40);
            this.btnAddBulb.TabIndex = 8;
            this.btnAddBulb.Text = "Додати лампочку";
            this.btnAddBulb.UseVisualStyleBackColor = true;
            this.btnAddBulb.Click += new System.EventHandler(this.btnAddBulb_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(335, 332);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(165, 40);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Очистити";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // textBoxInfo
            // 
            this.textBoxInfo.Location = new System.Drawing.Point(530, 278);
            this.textBoxInfo.Multiline = true;
            this.textBoxInfo.Name = "textBoxInfo";
            this.textBoxInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxInfo.Size = new System.Drawing.Size(342, 170);
            this.textBoxInfo.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 255);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "Базовий колір лампочки:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(332, 391);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 16);
            this.label2.TabIndex = 12;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(527, 255);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(130, 16);
            this.label3.TabIndex = 13;
            this.label3.Text = "Опис гірлянди:";
            // 
            // labelPower
            // 
            this.labelPower.AutoSize = true;
            this.labelPower.Location = new System.Drawing.Point(332, 391);
            this.labelPower.Name = "labelPower";
            this.labelPower.Size = new System.Drawing.Size(104, 16);
            this.labelPower.TabIndex = 14;
            this.labelPower.Text = "Потужність: 0 W";
            // 
            // labelPrice
            // 
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(332, 418);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(84, 16);
            this.labelPrice.TabIndex = 15;
            this.labelPrice.Text = "Ціна: 0 грн";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 461);
            this.Controls.Add(this.labelPrice);
            this.Controls.Add(this.labelPower);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxInfo);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnAddBulb);
            this.Controls.Add(this.comboBoxBlink);
            this.Controls.Add(this.checkBoxBlink);
            this.Controls.Add(this.comboBoxShape);
            this.Controls.Add(this.checkBoxShape);
            this.Controls.Add(this.comboBoxDecorColor);
            this.Controls.Add(this.checkBoxColor);
            this.Controls.Add(this.comboBoxBaseColor);
            this.Controls.Add(this.panelDraw);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Гірлянда — патерн Декоратор";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}