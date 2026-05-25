using Newtonsoft.Json;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;

namespace MOKO.ClickServer
{
    public class SrvHttp
    {
        public static Stream output;
        public static HttpListener server;
        public static bool flag = true;
        public static Thread thread;
        public static string text;
        public static string uri1 = "http://+:55007/SERVER/PLUGIN/WRITE/";
        public static string uri2 = "http://+:55007/SERVER/PLUGIN/READ/";
        
        public static ResponseConnection responseConnection = new ResponseConnection()
        {
            status = "ready",
            data = "",
            errorcode = 0,
            errorsourse = "",
            errorstatus = false
        };

        public static T Resiv = new T();

        private static MouseVM mouseEvents;

        public SrvHttp(MouseVM vm)
        {
            mouseEvents = vm;
            thread = new Thread(SrvHttpRun);
            thread.IsBackground = true;
            thread.Start();
        }

        public static void SrvHttpRun()
        {
            server = new HttpListener();
            // текущая ос не поддерживается
            if (!HttpListener.IsSupported) 
                return;
            server.Prefixes.Add(uri1);
            server.Prefixes.Add(uri2);
            //запускаем север
            server.Start();
            //сервер запущен? Тогда слушаем входящие соединения
            while (server.IsListening)
            {
                #region REQUEST
                //ожидаем входящие запросы
                HttpListenerContext context = server.GetContext();
                //получаем входящий запрос
                HttpListenerRequest request = context.Request;
                //обрабатываем POST запрос
                //запрос получен методом POST (пришли данные формы)
                #endregion REQUEST
                #region POST
                if (request.HttpMethod == "POST")
                {
                    responseConnection.status = "busy";
                    //есть данные от клиента?
                    if (!request.HasEntityBody) 
                        return;
                    //смотрим, что пришло
                    using (Stream body = request.InputStream)
                    {
                        using (StreamReader reader = new StreamReader(body))
                        {
                            text = reader.ReadToEnd();
                            //text = HttpUtility.UrlDecode(text, Encoding.UTF8);

                            try
                            {
                                Resiv = JsonConvert.DeserializeObject<T>(text);
                                if (Resiv.type == "set")
                                {
                                    Parser_CMDp(Resiv.command);
                                }
                                if (Resiv.type == "get")
                                {
                                    Parser_CMDg(Resiv.command);
                                }
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.ToString());
                            }

                            if (text == "stop")
                            {
                                flag = false;
                                server.Stop();
                                return;
                            }
                        }
                    }

                    //завершаем работу сервера
                    if (!flag) 
                        return;

                    //формируем ответ сервера:
                    string responseString = "";
                    responseConnection.status = "ready";

                    //отправка данных клиенту
                    HttpListenerResponse response = context.Response;
                    response.ContentType = "text/html; charset=UTF-8";
                    byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                    response.ContentLength64 = buffer.Length;
                    output = response.OutputStream;
                    output.Write(buffer, 0, buffer.Length); 
                }
                #endregion POST

                #region  GET
                if (request.HttpMethod == "GET")
                {
                    //отправка данных клиенту
                    string responseString = JsonConvert.SerializeObject(responseConnection);
                    HttpListenerResponse response = context.Response;
                    response.ContentType = "text/html; charset=UTF-8";
                    byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                    response.ContentLength64 = buffer.Length;
                    using (Stream outputStream = response.OutputStream)
                    {
                        outputStream.Write(buffer, 0, buffer.Length);
                    }
                }
                #endregion GET
            }

        }


        #region POST TO CONTROL
        public static void Parser_CMDp(string prefix_CMD)
        {
            // парсинг команды от REST запроса
            String prefix_CMD_f;
            String prefix_CMD_p;
            try
            {
                String[] pPrefix_CMD = prefix_CMD.Split('=');
                prefix_CMD_f = pPrefix_CMD[0].TrimEnd().TrimStart();
                prefix_CMD_p = pPrefix_CMD[1].TrimEnd().TrimStart();
            }
            catch
            {
                prefix_CMD_f = prefix_CMD.TrimEnd().TrimStart();
                prefix_CMD_p = prefix_CMD.TrimEnd().TrimStart();
            }

            string[] coord = prefix_CMD_p.Split(new char[] { ' ' }).Where(item => !String.IsNullOrEmpty(item)).ToArray();
            int x = 0;
            int y = 0;
            if ((coord.Length > 1) && (prefix_CMD_f != "PngPath"))
            {
                x = int.Parse(coord[0]);
                y = int.Parse(coord[1]);
            }

            switch (prefix_CMD_f)
            {
                case "MouseMove":
                    MouseClickNetLib.MouseClickNet.MouseClickInvoke(x, y, 0x01);
                    mouseEvents.X = x;
                    mouseEvents.Y = y;
                    break;
                case "MouseLeftClick":
                    mouseEvents.X = x;
                    mouseEvents.Y = y;
                    MouseClickNetLib.MouseClickNet.MouseClickInvoke(x, y, 0x01);
                    System.Threading.Thread.Sleep(100);
                    MouseClickNetLib.MouseClickNet.MouseClickInvoke(x, y, 0x02);
                    System.Threading.Thread.Sleep(100);
                    MouseClickNetLib.MouseClickNet.MouseClickInvoke(x, y, 0x04);
                    System.Threading.Thread.Sleep(100);
                    break;
                case "MouseRightClick":
                    mouseEvents.X = x;
                    mouseEvents.Y = y;
                    MouseClickNetLib.MouseClickNet.MouseClickInvoke(x, y, 0x01);
                    System.Threading.Thread.Sleep(100);
                    MouseClickNetLib.MouseClickNet.MouseClickInvoke(x, y, 0x08);
                    System.Threading.Thread.Sleep(100);
                    MouseClickNetLib.MouseClickNet.MouseClickInvoke(x, y, 0x10);
                    System.Threading.Thread.Sleep(100);
                    break;
                case "MouseMiddleClick":
                    mouseEvents.X = x;
                    mouseEvents.Y = y;
                    MouseClickNetLib.MouseClickNet.MouseClickInvoke(x, y, 0x01);
                    System.Threading.Thread.Sleep(100);
                    MouseClickNetLib.MouseClickNet.MouseClickInvoke(x, y, 0x0020);
                    System.Threading.Thread.Sleep(100);
                    MouseClickNetLib.MouseClickNet.MouseClickInvoke(x, y, 0x0040);
                    System.Threading.Thread.Sleep(100);
                    break;
                case "PngPath":
                    mouseEvents.Path = prefix_CMD_p;
                    break;
                case "Screenshot":
                    MouseClickNetLib.MouseClickNet.Screenshot("set");
                    break;

            }
            
        }
        #endregion POST TO CONTROL



        #region GET FROM CONTROL
        public static void Parser_CMDg(string prefix_CMD)
        {

            String prefix_CMD_f;
            String prefix_CMD_p;
            try
            {
                String[] pPrefix_CMD = prefix_CMD.Split('=');
                prefix_CMD_f = pPrefix_CMD[0].TrimEnd().TrimStart();
                prefix_CMD_p = pPrefix_CMD[1].TrimEnd().TrimStart();
            }
            catch
            {
                prefix_CMD_f = prefix_CMD.TrimEnd().TrimStart();
                prefix_CMD_p = prefix_CMD.TrimEnd().TrimStart();
            }

            switch(prefix_CMD_f)
            {
                case "Coordinates":
                    responseConnection.data = MouseClickNetLib.MouseClickNet.GetPrevMouseCoord();
                    string[] res = responseConnection.data.Split(new char[] {' '});
                    mouseEvents.X = int.Parse(res[0]);
                    mouseEvents.Y = int.Parse(res[1]);
                    responseConnection.data = responseConnection.data.Replace(" ", ";");
                    break;
                case "Screenshot":
                    responseConnection.data = MouseClickNetLib.MouseClickNet.Screenshot("get");
                    break;
                case "PngFile":
                    responseConnection.data = MouseClickNetLib.MouseClickNet.GetPngFile(mouseEvents.Path);
                    break;
            }
        }
        #endregion GET FROM CONTROL
    }
}
