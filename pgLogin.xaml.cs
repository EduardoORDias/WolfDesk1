using WolfDesk1;

namespace WolfDesk1
{
    public partial class pgLogin : ContentPage
    {
        public pgLogin()
        {
            InitializeComponent();
        }

        private async void btnEntrar_Clicked(object sender, EventArgs e)
        {
            // Vincular os campos com suas respectivas labels de validação
            ValidationComponent usuario =
                new ValidationComponent(txtUsuario, lblValidationUsuario);

            ValidationComponent senha =
                new ValidationComponent(txtSenha, lblValidationSenha);

            bool bUsuario = ValidarUsuario(usuario);
            bool bSenha = ValidarSenha(senha);

            if (!bUsuario || !bSenha)
                return;

            // Só chega aqui se estiver tudo certo
            await DisplayAlert("Informação", "Login com sucesso", "OK");
            Application.Current.MainPage = new NavigationPage(new pgPrincipal());
        }

        private bool ValidarUsuario(ValidationComponent Usuario)
        {
            bool resultado = false;

            if (Usuario.IsEmpty())
                Usuario.SetValidation("Informe o usuário.", true);
            else if (Usuario.GetText().Length < 3)
                Usuario.SetValidation("Usuário deve ter no mínimo 3 caracteres.", true);
            else if (Usuario.GetText() != "eduardo")
                Usuario.SetValidation("Usuário incorreto.", true);
            else
            {
                resultado = true;
                Usuario.HideValidation();
            }

            return resultado;
        }

        private bool ValidarSenha(ValidationComponent Senha)
        {
            bool resultado = false;

            if (Senha.IsEmpty())
                Senha.SetValidation("Informe a senha.", true);
            else if (Senha.GetText().Length < 5)
                Senha.SetValidation("Senha deve ter no mínimo 5 caracteres.", true);
            else if (Senha.GetText() != "wolfdesk")
                Senha.SetValidation("Senha incorreta.", true);
            else
            {
                resultado = true;
                Senha.HideValidation();
            }

            return resultado;
        }
    }
}