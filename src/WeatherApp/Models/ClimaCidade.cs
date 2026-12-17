using AplicativoMAUI.Models.OpenWeatherAPI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AplicativoMAUI.Models
{
    public class ClimaCidade : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string cidade { get; set; }

        private string Imagem { get; set; }

        public string imagem
        {
            get { return Imagem; }
            set
            {
                if (Imagem != value)
                {
                    Imagem = value;
                    OnPropertyChanged();
                }
            }
        }

        private int Temperatura { get; set; }

        public int temperatura
        {
            get { return Temperatura; }
            set
            {
                if (Temperatura != value)
                {
                    Temperatura = value;
                    OnPropertyChanged();
                }
            }
        }

        private string Descricao { get; set; }

        public string descricao
        {
            get { return Descricao; }
            set
            {
                if (Descricao != value)
                {
                    Descricao = value;
                    OnPropertyChanged();
                }
            }
        }


        public static string getImagemClima(string clima)
        {

            string imagem = "";
            switch (clima)
            {
                case "céu limpo":
                    if(DateTime.Now.Hour < 19 && DateTime.Now.Hour > 4)
                    {
                        imagem = "sol.png";
                    }
                    else
                    {
                        imagem = "lua.png";
                    }
                    
                    break;

                case string str when str.Contains("nublado") || str.Contains("nuvens"):
                    imagem = "nublado.png";
                    break;

                case "céu pouco nublado":
                    if (DateTime.Now.Hour < 19 && DateTime.Now.Hour > 4)
                    {
                        imagem = "pouco_nublado.png";
                    }
                    else
                    {
                        imagem = "noite_nublada.png";
                    }
                    break;

                case "trovoada":
                    imagem = "tempestade.png";
                    break;
                case string str when str.Contains("chuva") && !str.Contains("trovoada"):
                    imagem = "chuva.png";
                    break;
                case string str when str.Contains("chuva") && str.Contains("trovoada"):
                    imagem = "tempestade.png";
                    break;

                case "neve":
                    imagem = "neve.png";
                    break;

                case string str when str.Contains("chuvisco"):
                    imagem = "chuvisco.png";
                    break;

                case string str when str.Contains("nevoeiro") || str.Contains("neblina"):
                    imagem = "neblina.png";
                    break;

                default:
                    imagem = "";
                    break;
            }

            return imagem;
        }
    }
}
