using System;
using System.Windows.Forms;
using ProyectoIntegrador.Formularios;
using ProyectoIntegrador.Servicios;

namespace ProyectoIntegrador
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                Autenticacion autenticacion =
                    new Autenticacion();

                if (!autenticacion.ExisteConfiguracion())
                {
                    using FormConfiguracionInicial configuracion =
                        new FormConfiguracionInicial();

                    if (configuracion.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                Application.Run(new FormLogincs());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "HOMESAFE - Seguridad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}