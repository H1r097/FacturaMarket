using System;

namespace Controlador
{
    public class ControladorExcepciones : ApplicationException
    {
        public ControladorExcepciones(string mensaje, Exception original)
            : base(mensaje, original)
        {
        }

        public ControladorExcepciones(string mensaje)
            : base(mensaje)
        {
        }
    }
}
