namespace HolaMundoWeb
{
    public class GreetingService
    {
        public string GetHtml()
        {
            // Retornamos el HTML con un diseno sencillo, fondo degradado y animacion de entrada
            return @"
            <!DOCTYPE html>
            <html lang='es'>
            <head>
                <meta charset='UTF-8'>
                <title>Proyecto Final DevOps</title>
                <style>
                    body {
                        background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
                        color: #ffffff;
                        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                        display: flex;
                        justify-content: center;
                        align-items: center;
                        height: 100vh;
                        margin: 0;
                        text-align: center;
                    }
                    .contenedor {
                        animation: aparecer 2s ease-in-out;
                        background: rgba(255, 255, 255, 0.1);
                        padding: 40px;
                        border-radius: 15px;
                        box-shadow: 0 8px 32px 0 rgba(0, 0, 0, 0.37);
                        backdrop-filter: blur(4px);
                    }
                    @keyframes aparecer {
                        from { opacity: 0; transform: translateY(-30px); }
                        to { opacity: 1; transform: translateY(0); }
                    }
                    h1 {
                        font-size: 2.5em;
                        margin-bottom: 20px;
                    }
                    h2 {
                        font-size: 1.5em;
                        font-weight: normal;
                        color: #b3d4ff;
                    }
                </style>
            </head>
            <body>
                <div class='contenedor'>
                    <h1>Este es mi proyecto de final de cuatrimestre!</h1>
                    <h2>Alexis Araujo</h2>
                    <h2>Matricula: 20241120</h2>
                </div>
            </body>
            </html>";
        }
    }
}