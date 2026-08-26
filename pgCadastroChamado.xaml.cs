using WolfDesk1;

namespace WolfDesk1
{
    public partial class pgCadastroChamado : ContentPage
    {
        public pgCadastroChamado()
        {
            InitializeComponent();
        }

        private async void btnSalvar_Clicked(object sender, EventArgs e)
        {
            ValidationComponent titulo = new ValidationComponent(txtTitulo, lblValidationTitulo);
            ValidationComponent descricao = new ValidationComponent(txtDescricao, lblValidationDescricao);
            ValidationComponent categoria = new ValidationComponent(txtCategoria, lblValidationCategoria);
            ValidationComponent prioridade = new ValidationComponent(txtPrioridade, lblValidationPrioridade);
            ValidationComponent setor = new ValidationComponent(txtSetor, lblValidationSetor);
            ValidationComponent nome = new ValidationComponent(txtNome, lblValidationNome);
            ValidationComponent email = new ValidationComponent(txtEmail, lblValidationEmail);

            bool bTitulo = ValidarTitulo(titulo);
            bool bDescricao = ValidarDescricao(descricao);
            bool bCategoria = ValidarCategoria(categoria);
            bool bPrioridade = ValidarPrioridade(prioridade);
            bool bSetor = ValidarSetor(setor);
            bool bNome = ValidarNome(nome);
            bool bEmail = ValidarEmail(email);

            if (!bTitulo || !bDescricao || !bCategoria || !bPrioridade
                || !bSetor || !bNome || !bEmail)
                return;

            await DisplayAlert("Informação", "Chamado cadastrado com sucesso!", "OK");
            await Navigation.PopAsync();
        }

        private bool ValidarTitulo(ValidationComponent Titulo)
        {
            bool resultado = false;

            if (Titulo.IsEmpty())
                Titulo.SetValidation("Informe o título do chamado.", true);
            else if (Titulo.GetText().Length < 5)
                Titulo.SetValidation("Título deve ter no mínimo 5 caracteres.", true);
            else if (Titulo.GetText().All(char.IsDigit))
                Titulo.SetValidation("Título não pode ser só números.", true);
            else
            {
                resultado = true;
                Titulo.HideValidation();
            }

            return resultado;
        }

        private bool ValidarDescricao(ValidationComponent Descricao)
        {
            bool resultado = false;

            if (Descricao.IsEmpty())
                Descricao.SetValidation("Descreva o problema.", true);
            else if (Descricao.GetText().Length < 15)
                Descricao.SetValidation("Descrição deve ter no mínimo 15 caracteres.", true);
            else
            {
                resultado = true;
                Descricao.HideValidation();
            }

            return resultado;
        }

        private bool ValidarCategoria(ValidationComponent Categoria)
        {
            bool resultado = false;
            string[] opcoes = { "hardware", "software", "rede", "outros" };

            if (Categoria.IsEmpty())
                Categoria.SetValidation("Informe a categoria.", true);
            else if (!opcoes.Contains(Categoria.GetText().ToLower()))
                Categoria.SetValidation("Categoria inválida. Use: Hardware, Software, Rede ou Outros.", true);
            else
            {
                resultado = true;
                Categoria.HideValidation();
            }

            return resultado;
        }

        private bool ValidarPrioridade(ValidationComponent Prioridade)
        {
            bool resultado = false;
            string[] opcoes = { "baixa", "média", "media", "alta", "urgente" };

            if (Prioridade.IsEmpty())
                Prioridade.SetValidation("Informe a prioridade.", true);
            else if (!opcoes.Contains(Prioridade.GetText().ToLower()))
                Prioridade.SetValidation("Prioridade inválida. Use: Baixa, Média, Alta ou Urgente.", true);
            else
            {
                resultado = true;
                Prioridade.HideValidation();
            }

            return resultado;
        }

        private bool ValidarSetor(ValidationComponent Setor)
        {
            bool resultado = false;

            if (Setor.IsEmpty())
                Setor.SetValidation("Informe o setor.", true);
            else if (Setor.GetText().Length < 3)
                Setor.SetValidation("Setor deve ter no mínimo 3 caracteres.", true);
            else if (Setor.GetText().Any(char.IsDigit))
                Setor.SetValidation("Setor não pode conter números.", true);
            else
            {
                resultado = true;
                Setor.HideValidation();
            }

            return resultado;
        }

        private bool ValidarNome(ValidationComponent Nome)
        {
            bool resultado = false;

            if (Nome.IsEmpty())
                Nome.SetValidation("Informe seu nome.", true);
            else if (Nome.GetText().Length < 3)
                Nome.SetValidation("Nome deve ter no mínimo 3 caracteres.", true);
            else if (!Nome.GetText().Contains(' '))
                Nome.SetValidation("Informe nome e sobrenome.", true);
            else
            {
                resultado = true;
                Nome.HideValidation();
            }

            return resultado;
        }

        private bool ValidarEmail(ValidationComponent Email)
        {
            bool resultado = false;

            if (Email.IsEmpty())
                Email.SetValidation("Informe o e-mail.", true);
            else if (!Email.GetText().Contains('@'))
                Email.SetValidation("Informe um e-mail válido.", true);
            else if (!Email.GetText().Contains('.'))
                Email.SetValidation("Informe um e-mail válido.", true);
            else
            {
                resultado = true;
                Email.HideValidation();
            }

            return resultado;
        }
    }
}