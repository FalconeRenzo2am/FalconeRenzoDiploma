namespace GestionMaterialesConstruccion.Controladoras
{
    /// <summary>
    /// Validaciones de formato reutilizables por las controladoras.
    /// </summary>
    public static class Validaciones
    {
        /// <summary>Verdadero si el texto tiene solo dígitos (0-9).</summary>
        public static bool EsNumerico(string valor) =>
            !string.IsNullOrWhiteSpace(valor) && valor.All(char.IsDigit);

        /// <summary>Verdadero si el email contiene un "@" y un ".com".</summary>
        public static bool EsEmailValido(string valor) =>
            !string.IsNullOrWhiteSpace(valor) && valor.Contains("@") && valor.Contains(".com");
    }
}
