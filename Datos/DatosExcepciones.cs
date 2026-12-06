using System;

namespace Datos
{
    public class DatosExcepciones : ApplicationException
    {
        public DatosExcepciones(string mensaje, Exception original)
            : base(mensaje, original)
        {
        }

        public DatosExcepciones(string mensaje)
            : base(mensaje)
        {
        }
    }
}
