namespace WolfDesk1
{

    public class ValidationComponent
    {
        private InputView EntryText { get; set; }
        private Label LabelInformation { get; set; }

        public ValidationComponent(InputView txtCampo, Label lblValidation)
        {
            EntryText = txtCampo;
            LabelInformation = lblValidation;
        }

        public string GetText()
        {
            return EntryText.Text;
        }

        public void SetValidation(string MsgValidation)
        {
            LabelInformation.Text = MsgValidation;
            LabelInformation.IsVisible = true;
        }


        public void SetValidation(string MsgValidation, bool IsTremer)
        {
            if (IsTremer)
                Animation.Tremer(EntryText);
            SetValidation(MsgValidation);
        }

        public void HideValidation()
        {
            LabelInformation.IsVisible = false;
        }

        public bool IsEmpty()
        {
            return string.IsNullOrEmpty(EntryText.Text);
        }
    }
}