using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using Microsoft.SqlServer.Server;
using System.Windows;
using static ClearSitef.ParametrosToken;
using System.Security.Cryptography;
using Microsoft.Win32;
using System.Runtime;
using System.Linq.Expressions;

namespace ClearSitef
{
    [Guid("00ED41D7-E9C9-4700-B60D-9780174E418A")]
    [InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
    public interface _ClsClearSitef
    {
        [DispId(1)]
        string MenuSitef_Op02(string elURL, string ElParametro, string laOpcion);

        [DispId(2)]
        string MenuSitef_Op03(string elURL, string ElParametro, string laOpcion, string elComprobante, string tipoTarjeta, string elMonto);

        [DispId(3)]
        string MenuSitef_Op05(string elURL, string ElParametro, string laOpcion);

        [DispId(4)]
        string MenuSitef_Op06(string elURL, string ElParametro, string laOpcion);

        [DispId(5)]
        string MenuSitef_Op11(string elURL, string ElParametro, string laOpcion);

        [DispId(6)]
        string MenuSitef_Op00(string elURL, double elMonto, string laFactura, string laFechaFact, string laHoraFact, string laTarjeta, string laCedula, string elTipoCuenta);

        [DispId(7)]
        string TokenSitefAPI(string elURL, string elUsuario, string laContrasena);

        [DispId(8)]
        string VueltoAPI(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string elId, string elTelefono, int elBancoR, int elBancoE, string laFactura, double elMonto);

        [DispId(9)]
        string VerificarPagoAPI(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, double elMonto, string laReferencia, string elTelefono, int elBancoE, string laFactura, int elBancoR, string laFecha);

        [DispId(10)]
        string ReportePMAPI(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string FechaIni, string FechaFin, string TipoReporte, int ElBancoA);

        [DispId(11)]
        string Cashea_1(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string laId, string laFactura, double elMonto);

        [DispId(12)]
        string Cashea_2(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string laId, string laFactura, string laOrden);
        
        [DispId(13)]
        string Cashea_3(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string laId, string laFactura, double elMonto, string laOrden);
        
        [DispId(14)]
        string VerificarZelle(string elUrl, string elUsuario, string elToken, int elIdBranch, string elCodeStall, int elBancoDestino, string laReferencia, double elMonto, string elTelefono, string elNumeroSecuencial, string laFecha);

        [DispId(15)]
        string VerifTrfAPI(string elUrl, string elUsuario, string elToken, int elIdBranch, string elCodeStall, double elMonto, string laReferencia, string elID, int elBancoR, int elBancoE, string laFecha);
      
        [DispId(16)]
        string CasheaV2(string laopcion, string losParametros);
       
    }
    [Guid("5888507D-CF94-492C-8150-5A6F9EAA04F1")]
    [ClassInterface(ClassInterfaceType.None)]
    [ComVisible(true)]
    [ProgId("ClearSitef.ClsClearSitef")]
    public class ClsClearSitef : _ClsClearSitef
    {
       
        public static string MD5Hash(string text)
        {
            MD5 md5 = new MD5CryptoServiceProvider();

            //compute hash from the bytes of text  
            md5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(text));


            //get hash result after compute it  
            byte[] result = md5.Hash;

            StringBuilder strBuilder = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
            {
                //change it into 2 hexadecimal digits  
                //for each byte  
                strBuilder.Append(result[i].ToString("x2"));
            }
            //MessageBox.Show(strBuilder.ToString());
            return strBuilder.ToString();
        }
        public string ValorASP(string elRegistro)
        {
            string RegistryPath = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\ProfileList\";
            RegistryKey re = null;
            using (RegistryKey laClave = Registry.LocalMachine.OpenSubKey(RegistryPath))
            {
                if (laClave != null)
                {
                    foreach (string subClave in laClave.GetSubKeyNames())
                    {
                        string direcionRegistro = elRegistro + subClave + @"\ProfileImagePath";
                        if (direcionRegistro != null)
                        {
                            string r = direcionRegistro.Replace("HKEY_CURRENT_USER", "");
                            string d = subClave + r;
                            if (d != null)
                            {
                                 re = Registry.Users.OpenSubKey(d);
                                
                                break;
                            }
                            else
                            {
                                return "ERROR";
                            }
                        }
                        else
                        {
                            return "ERROR";
                        }
                    }
                    return Convert.ToString(re);
                }
                else
                {
                    return "ERROR";
                }
                
            }
            
        }
        public Boolean EstaActivo()
        {
            string Valor2 = "";
            string v2 = "";
            string Valor1 = "";
            string v1 = "";
            RegistryKey elSerial = Registry.CurrentUser.OpenSubKey(@"Software\VB And VBA Program Settings\ClearLight\General");
            if (elSerial != null)
            {
                Valor2 = Convert.ToString(elSerial.GetValue("Serial", null));
            }
            else
            {
                v2 = ValorASP(@"Software\VB And VBA Program Settings\ClearLight\General");
            }
                RegistryKey laKey = Registry.CurrentUser.OpenSubKey(@"Software\VB And VBA Program Settings\VSL\CONFIG\Sitef");
            if (laKey != null)
            {
                Valor1 = Convert.ToString(laKey.GetValue("Key", null));
            }
            else
            {
                v1 = ValorASP(@"Software\VB And VBA Program Settings\VSL\CONFIG\Sitef");
            }
            
            if (Valor1 == MD5Hash(Valor2) || v1==MD5Hash(v2))
            {
                return true;
            }
            else
            {
                MessageBox.Show("LIBRERIA NO ACTIVA");
                return false;
            }

        }
        public string MenuSitef_Op02(string elURL, string ElParametro, string laOpcion) 
        {
          if (EstaActivo() == false) {
                return "ERROR";
            }
            cMenuSitef elMenu = new cMenuSitef();
            var laRespuesta = "";
            switch (ElParametro)
            {
                case "2":
                    laRespuesta = elMenu.MenuSitefAsync(elURL, ElParametro, laOpcion).Result;
                    break;
                default:
                    laRespuesta = "SIN OPCIONES";
                    break;
            }
            // MessageBox.Show(Convert.ToString(laRespuesta));
            return Convert.ToString(laRespuesta);
        }
        public string MenuSitef_Op03(string elURL, string ElParametro, string laOpcion, string elComprobante, string tipoTarjeta, string elMonto) 
        {
            if (EstaActivo() == false)
            {
                return "ERROR";
            }
            cMenuSitef elMenu = new cMenuSitef();
            var laRespuesta = "";
            switch (ElParametro)
            {
                case "3":
                    laRespuesta = elMenu.MenuSitefAnular(elURL, ElParametro, laOpcion, elComprobante, tipoTarjeta, elMonto).Result;
                    break;
                default:
                    laRespuesta = "SIN OPCIONES";
                    break;
            }
            // MessageBox.Show(Convert.ToString(laRespuesta));
            return Convert.ToString(laRespuesta);
        }
        public string MenuSitef_Op05(string elURL, string ElParametro, string laOpcion)
        {
            if (EstaActivo() == false)
            {
                return "ERROR";
            }
            cMenuSitef elMenu = new cMenuSitef();
            var laRespuesta = "";
            switch (ElParametro)
            {
                case "5":
                    laRespuesta = elMenu.MenuSitefCierrePlatco(elURL, ElParametro, laOpcion).Result;
                    break;
                default:
                    laRespuesta = "SIN OPCIONES";
                    break;
            }
            // MessageBox.Show(Convert.ToString(laRespuesta));
            return Convert.ToString(laRespuesta);
        }
        
        public string MenuSitef_Op06(string elURL, string ElParametro, string laOpcion)
        {
            cMenuSitef elMenu = new cMenuSitef();
            var laRespuesta = "";
            switch (ElParametro)
            {
                case "6":
                    laRespuesta = elMenu.MenuSitefCierreCredicard(elURL, ElParametro, laOpcion).Result;
                    break;
                default:
                    laRespuesta = "SIN OPCIONES";
                    break;
            }
            // MessageBox.Show(Convert.ToString(laRespuesta));
            return Convert.ToString(laRespuesta);
        }
        public string MenuSitef_Op11(string elURL, string ElParametro, string laOpcion)
        {
            if (EstaActivo() == false)
            {
                return "ERROR";
            }
            cMenuSitef elMenu = new cMenuSitef();
            var laRespuesta = "";
            switch (ElParametro)
            {
                case "11":
                    laRespuesta = elMenu.MenuSitefReportePlatco(elURL, ElParametro, laOpcion).Result;
                    break;
                default:
                    laRespuesta = "SIN OPCIONES";
                    break;
            }
            // MessageBox.Show(Convert.ToString(laRespuesta));
            return Convert.ToString(laRespuesta);
        }
        public string MenuSitef_Op00(string elURL, double elMonto, string laFactura, string laFechaFact, string laHoraFact, string laTarjeta, string laCedula, string elTipoCuenta)
        {
            if (EstaActivo() == false)
            {
                return "ERROR";
            }
            cMerchant elMerchant = new cMerchant();
            var laRespuesta = "";
            laRespuesta = elMerchant.MerchantSitefPago(elURL, elMonto, laFactura, laFechaFact, laHoraFact, laTarjeta, laCedula, elTipoCuenta).Result;
            // MessageBox.Show(Convert.ToString(laRespuesta));
            return Convert.ToString(laRespuesta);
        }
        public string TokenSitefAPI(string elURL, string elUsuario, string laContrasena)
        {
            // MessageBox.Show("ACTIVANDO SITEF");
            if (EstaActivo() == false)
            {
                return "ERROR";
            }
            cTokenAPI elToken = new cTokenAPI();
            var laRespuesta = "";
            laRespuesta = elToken.TokenApi(elURL, elUsuario, laContrasena).Result;
            // MessageBox.Show(Convert.ToString(laRespuesta));
            return Convert.ToString(laRespuesta);
        }
        public string VueltoAPI(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string elId, string elTelefono, int elBancoR, int elBancoE, string laFactura, double elMonto)
        {
            if (EstaActivo() == false)
            {
                return "ERROR";
            }
            cVueltoElectronico elVuelto = new cVueltoElectronico();
            var laRespuesta = "";
            laRespuesta = elVuelto.EmitirVueltoAPI(elURL, elUsuario, elToken, elIdBranch, elCodeStall, elId, elTelefono, elBancoR, elBancoE, laFactura, elMonto).Result;
            // MessageBox.Show(Convert.ToString(laRespuesta));
            return Convert.ToString(laRespuesta);
        }
        public string VerificarPagoAPI(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, double elMonto, string laReferencia, string elTelefono, int elBancoE, string laFactura, int elBancoR, string laFecha)
        {
            if (EstaActivo() == false)
            {
                return "ERROR";
            }
            cVerificarPago laVerificacion = new cVerificarPago();
            var laRespuesta = "";
            laRespuesta = laVerificacion.VerificarPagoAPI(elURL, elUsuario, elToken, elIdBranch, elCodeStall, elMonto, laReferencia, elTelefono, elBancoE, laFactura, elBancoR, laFecha).Result;
            // MessageBox.Show(Convert.ToString(laRespuesta));
            return Convert.ToString(laRespuesta);
        }
        public string ReportePMAPI(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string FechaIni, string FechaFin, string TipoReporte, int ElBancoA) 
        {
            if (EstaActivo() == false) 
            {
                return "ERROR";
            }
            cReporteSitef elReporte = new cReporteSitef();
            var laRespuesta = "";
            laRespuesta = elReporte.ReportePM(elURL, elUsuario, elToken, elIdBranch, elCodeStall, FechaIni, FechaFin, TipoReporte, ElBancoA).Result;
            return Convert.ToString(laRespuesta);        
        }
        public string Cashea_1(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string laId, string laFactura, double elMonto)
        {
            if (EstaActivo() == false)
            {
                return "ERROR";
            }
            cCashea Cashea = new cCashea();
            var laRespuesta = "";
            laRespuesta = Cashea.Cashea_1(elURL, elUsuario, elToken, elIdBranch, elCodeStall, laId, laFactura, elMonto).Result;
            return Convert.ToString(laRespuesta);
        }
        public string Cashea_2(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string laId, string laFactura, string laOrden)
        {
            if (EstaActivo() == false)
            {
                return "ERROR";
            }
            cCashea Cashea = new cCashea();
            var laRespuesta = "";
            laRespuesta = Cashea.Cashea_2(elURL, elUsuario, elToken, elIdBranch, elCodeStall, laId, laFactura, laOrden).Result;
            return Convert.ToString(laRespuesta);
        }
        public string Cashea_3(string elURL, string elUsuario, string elToken, int elIdBranch, string elCodeStall, string laId, string laFactura, double elMonto, string laOrden)
        {
            if (EstaActivo() == false)
            {
                return "ERROR";
            }
            cCashea Cashea = new cCashea();
            var laRespuesta = "";
            laRespuesta = Cashea.Cashea_3(elURL, elUsuario, elToken, elIdBranch, elCodeStall, laId, laFactura, elMonto, laOrden).Result;
            return Convert.ToString(laRespuesta);
        }
        public string VerificarZelle(string elUrl, string elUsuario, string elToken, int elIdBranch, string elCodeStall, int elBancoDestino, string laReferencia, double elMonto, string elTelefono, string elNumeroSecuencial, string laFecha)
        {
            if (EstaActivo() == false) { return "ERROR"; }
            cZelleSitef elZelle = new cZelleSitef();
            var laRespuesta = "";
            laRespuesta = elZelle.VerificarZelle(elUrl, elUsuario, elToken, elIdBranch, elCodeStall, elBancoDestino, laReferencia, elMonto, elTelefono, elNumeroSecuencial, laFecha).Result;
            return Convert.ToString(laRespuesta);       
         }
        
        public string VerifTrfAPI(string elUrl, string elUsuario, string elToken, int elIdBranch, string elCodeStall, double elMonto, string laReferencia, string elID, int elBancoR, int elBancoE, string laFecha)
        {
            if (EstaActivo() == false) { return "ERROR"; }
            cVerificarTransferencia laTransf = new cVerificarTransferencia();
            var laRespuesta = "";
            laRespuesta = laTransf.VerificarTransfAPI(elUrl, elUsuario, elToken, elIdBranch, elCodeStall, elMonto, laReferencia, elID, elBancoR, elBancoE, laFecha).Result;
            return Convert.ToString(laRespuesta);
        }
        public string CasheaV2(string laopcion, string losParametros)
        {
            if (EstaActivo() == false) { return "ERROR"; }
            var LosParametros = losParametros.Split(';');
            switch (laopcion)
            {
                case "obtener-cajas":
                    cCasheaV2 laCashea = new cCasheaV2();
                    var laRespuesta = "";
                    laRespuesta = laCashea.CajaCashea(Convert.ToString(losParametros[0]), Convert.ToString(losParametros[1]), Convert.ToString(losParametros[2]), losParametros[3], Convert.ToString(losParametros[4]), Convert.ToString(losParametros[5])).Result;
                    break;
            }
            return "Cashea V2";
        }


    }

}

