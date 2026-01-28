using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.IO;
using Ionic.Zip;
using System.Windows;
namespace WpfApplication2.CLASES
{
    public class ClassFtp
    {
        IPHostEntry host;
        string localIP = "";
        public void ObtenerIp()
        {

            host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily.ToString() == "InterNetwork")
                {
                    localIP = ip.ToString();
                }
            }

        }
       

        public Boolean Download(string filePath, string fileName)
        {
            FtpWebRequest reqFTP;
            try
            {
                if (!System.IO.Directory.Exists(filePath + fileName))
                {
                    System.IO.Directory.CreateDirectory(filePath);
                }
                FileStream outputStream = new FileStream(filePath + fileName, FileMode.Create);

                ObtenerIp();


                
                
                //  if (localIP.Substring(0, 6) == "172.16")
                //{
                  
                //             reqFTP = ((FtpWebRequest)FtpWebRequest.Create("ftp://172.16.91.2/OficinasCentrales/ArchivosDeInstalacion/" + fileName));
                          
                       

                //}
                //  else if (localIP.Substring(0, 6) == "172.30" || localIP.Substring(0, 7) == "192.168")
                //  {


                //      reqFTP = ((FtpWebRequest)FtpWebRequest.Create("ftp://192.168.159.7/OficinasCentrales/ArchivosDeInstalacion/" + fileName));
                     

                //  }
                //  else {
                      
                      reqFTP = ((FtpWebRequest)FtpWebRequest.Create("ftp://itvoc.dyndns.org/OficinasCentrales/ArchivosDeInstalacion/" + fileName));
                  //}

                reqFTP.Method = WebRequestMethods.Ftp.DownloadFile;
                reqFTP.UseBinary = true;
               // reqFTP.Credentials = new NetworkCredential("ITV-FTP-001", "**0pt1mu5**","DC-OC-ITAVU");
                reqFTP.Credentials = new NetworkCredential("ITV-FTP-001", "**0pt1mu5**", "DC-OC-ITAVU");
                //reqFTP.UsePassive = false;
                FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
                Stream ftpStream = response.GetResponseStream();
                
                long cl = response.ContentLength;
                int bufferSize = 2048;
                
                int readCount;
                byte[] buffer = new byte[bufferSize];

                readCount = ftpStream.Read(buffer, 0, bufferSize);
                while (readCount > 0)
                {
                    outputStream.Write(buffer, 0, readCount);
                    readCount = ftpStream.Read(buffer, 0, bufferSize);
                }

                ftpStream.Close();
                outputStream.Close();
                response.Close();

                return true;
            }
            catch (Exception ex)
            {
               
                MessageBox.Show(ex.Message);
                return false;
            }
        }


      //public Boolean descargarFic( string dirLocal,string ficFTP)
      //  {
      //      ObtenerIp();
      //     FtpWebRequest dirFtp=null;
      //     if (localIP.Substring(0, 3) == "192")
      //     {
      //         dirFtp = ((FtpWebRequest)FtpWebRequest.Create("ftp://itvoc.dyndns.org/OficinasCentrales/ArchivosDeInstalacion/" + ficFTP));
      //     }
      //     else 
      //     { 
      //         dirFtp = ((FtpWebRequest)FtpWebRequest.Create("ftp://172.16.90.2/OficinasCentrales/ArchivosDeInstalacion/" + ficFTP)); 
      //     }
      //          // Los datos del usuario (credenciales)
      //          NetworkCredential cr = new NetworkCredential("ITV-SMF-001", "1t4vul4n");
      //          dirFtp.Credentials = cr;

      //          // El comando a ejecutar usando la enumeración de WebRequestMethods.Ftp
      //          dirFtp.Method = WebRequestMethods.Ftp.DownloadFile;
      //          try
      //          {
      //              // Obtener el resultado del comando
      //              StreamReader reader =
      //                  new StreamReader(dirFtp.GetResponse().GetResponseStream());
                
      //          // Leer el stream
      //          string res = reader.ReadToEnd();

      //          // Mostrarlo.
      //          //Console.WriteLine(res);

      //          // Guardarlo localmente con la extensión .txt
                

      //          string ficLocal = Path.Combine(dirLocal, Path.GetFileName(ficFTP) );


      //          if (!System.IO.Directory.Exists(dirLocal))
      //          {
      //              System.IO.Directory.CreateDirectory(ficLocal);
      //          }

      //          StreamWriter sw = new StreamWriter(ficLocal, false, Encoding.UTF8);
      //          sw.Write(res);
      //          sw.Close();

      //          // Cerrar el stream abierto.
      //          reader.Close();
      //              return true;
      //          }
      //          catch { return false; }
            
      //  }

      public string[] LeerArchivo(string ruta)
      {
          string line = "";
          string[] arrText = new string[2];
          int i = 0;
          try
          {
              //Pass the file path and file name to the StreamReader constructor
              StreamReader sr = new StreamReader(ruta);

              //Read the first line of text
              // line = sr.ReadLine();

              ////Continue to read until you reach end of file
              while (line != null)
              {

                  //Read the next line
                  line = sr.ReadLine();
                  arrText[i] = line;
                  i++;
              }

              //close the file

              sr.Close();

          }
          catch (Exception e)
          {
              Console.WriteLine("Exception: " + e.Message);
          }
          return arrText;

      }
        public void EliminarArchivo(string ruta)
      {
          if (System.IO.File.Exists(ruta))
          {
              using (StreamWriter sw = File.CreateText(ruta)) { }

              File.Delete(ruta);
          }


      }
        public Boolean DescromprimirZip(string ArchivoZip, string RutaGuardar)
        {
            try
            {
                using (ZipFile zip = ZipFile.Read(ArchivoZip))
                {
                   

                    zip.ExtractAll(RutaGuardar);
                    zip.Dispose();

                }

                return true;
            }
            catch
            {
                return false;

            }

        }
       

    }
}
