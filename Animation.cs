namespace WolfDesk1
{

    public static class Animation
    {

        static public async void Tremer(VisualElement elemento)
        {
            if (elemento == null)
                return;

            uint tempo = 50;

            var deslocamentos = new[] { -15, 15, -10, 10, -5, 5 };

            foreach (var movimento in deslocamentos)
            {
                await elemento.TranslateTo(movimento, 0, tempo);
            }
            elemento.TranslationX = 0;
        }
    }
}