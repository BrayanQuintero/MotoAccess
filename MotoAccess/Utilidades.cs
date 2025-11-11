using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MotoAccess
{
    public static class Utilidades
    {
        public static string ObtenerFechaActual()
        {
            return DateTime.Now.ToString("dd/MM/yyyy");
        }

        public static string ObtenerHoraActual()
        {
            return DateTime.Now.ToString("HH:mm");
        }


        public class Ubicacion
        {
            public string city { get; set; }
            public string regionName { get; set; }
            public string query { get; set; }
        }

        public static Ubicacion ObtenerUbicacion()
        {
            using (WebClient wc = new WebClient())
            {
                string json = wc.DownloadString("http://ip-api.com/json/");
                return JsonConvert.DeserializeObject<Ubicacion>(json);
            }
        }
    }



    public class TextBoxEvent
    {
        public void textKeyPress(KeyPressEventArgs e)
        {
            // Permitir letras y acentos
            if (char.IsLetter(e.KeyChar) || e.KeyChar == 'ñ' || e.KeyChar == 'Ñ')
            { e.Handled = false; }
            // Bloquear ENTER
            else if (e.KeyChar == Convert.ToChar(Keys.Enter))
            { e.Handled = true; }
            // Permitir teclas de control como Backspace
            else if (char.IsControl(e.KeyChar))
            { e.Handled = false; }
            //Permitir espacios
            else if (char.IsSeparator(e.KeyChar))
            { e.Handled = false; }
            else
            {
                e.Handled = true; // Bloquear cualquier otra tecla
            }

        }


        public void numberKeyPress(KeyPressEventArgs e)
        {
            //Condicion que solo nos permite ingresar datos de tipo numericos
            if (char.IsDigit(e.KeyChar)) { e.Handled = false; }
            //Condicion que no permite saltos de linea al teclear ENTER
            else if (e.KeyChar == Convert.ToChar(Keys.Enter)) { e.Handled = true; }
            //Condicion que no permiute ingresar datos de tipo texto
            else if (char.IsLetter(e.KeyChar)) { e.Handled = true; }

            //Condicion para utilizar el backspace (tecla de borrar)
            else if (char.IsControl(e.KeyChar)) { e.Handled = false; }

            //Condicion que nos permite utilizar la tecla de espacio
            else if (char.IsSeparator(e.KeyChar)) { e.Handled = true; }
            else { e.Handled = true; }
        }


        public void passwordKeyPress(KeyPressEventArgs e)
        {
            // Bloquear ENTER
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {
                e.Handled = true;
            }
            // Bloquear espacios
            else if (char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
            // Bloquear letras acentuadas y ñ/Ñ
            else if ("áéíóúÁÉÍÓÚñÑ".Contains(e.KeyChar))
            {
                e.Handled = true;
            }
            // Permitir letras (sin tildes ni ñ), números y caracteres especiales
            else if (char.IsLetterOrDigit(e.KeyChar) || char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = false;
            }
            // Permitir backspace y otras teclas de control
            else if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }


        public bool comprobarFormatoEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }


    }

    public class UploadImage
    {
        private OpenFileDialog fd = new OpenFileDialog();

        public void cargarImagen(PictureBox pbxInfo)
        {
            pbxInfo.WaitOnLoad = true;
            fd.Filter = "Imagenes| *.jpeg;*.jpg;*.gif;*.png;*.bmp";
            fd.ShowDialog();

            if (fd.FileName != string.Empty)
            {
                pbxInfo.ImageLocation = fd.FileName;
            }

        }

        public byte[] ImageToByte(Image img)
        {
            ImageConverter converter = new ImageConverter();
            return (byte[])converter.ConvertTo(img, typeof(byte[]));
        }

        public Image byteArrayToImage(byte[] byteArray)
        {
            MemoryStream ms = new MemoryStream(byteArray);
            Image returnImage = Image.FromStream(ms);
            return returnImage;
        }
    }



}
