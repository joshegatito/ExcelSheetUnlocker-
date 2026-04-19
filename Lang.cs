namespace ExcelUnlocker
{
    internal static class Lang
    {
        public enum Language { EN, ES }

        private static Language _current = Language.EN;
        public static Language Current => _current;
        public static void Set(Language lang) => _current = lang;
        private static string T(string en, string es) => _current == Language.EN ? en : es;

        // ── Window ────────────────────────────────────────────────────────────
        public static string AppTitle => T("Excel Unlocker", "Excel Unlocker");

        // ── Toolbar ───────────────────────────────────────────────────────────
        public static string TbOpen   => T("Open",     "Abrir");
        public static string TbUnlock => T("Unlock",   "Desbloquear");
        public static string TbClear  => T("Clear",    "Limpiar");
        public static string TbLang      => T("Language",   "Idioma");
        public static string TbEncrypted => T("Encrypted?", "¿Cifrado?");

        // ── ListView columnas ─────────────────────────────────────────────────
        public static string ColName     => T("Name",     "Nombre");
        public static string ColType     => T("Type",     "Tipo");
        public static string ColSize     => T("Size",     "Tamaño");
        public static string ColStatus   => T("Status",   "Estado");
        public static string WordFile    => T("File",     "Archivo");

        // ── Opciones ──────────────────────────────────────────────────────────
        public static string Overwrite => T("Overwrite original file", "Sobreescribir archivo original");
        public static string UnlockVba => T("Unlock VBA project",      "Desbloquear proyecto VBA");

        // ── Status bar ────────────────────────────────────────────────────────
        public static string StatusReady      => T("Ready", "Listo");
        public static string StatusFile       => T("{0} file(s) loaded",   "{0} archivo(s) cargado(s)");
        public static string StatusProcessing => T("Processing: {0}",      "Procesando: {0}");
        public static string StatusWorking    => T("Working...",            "Procesando...");
        public static string StatusDone       => T("Unlocked",              "Desbloqueado");
        public static string StatusDoneAll    => T("{0} file(s) processed", "{0} archivo(s) procesado(s)");

        // ── Errores (columna Status) ──────────────────────────────────────────
        public static string ErrWrite   => T("Error: cannot write",   "Error: sin permisos");
        public static string ErrVba     => T("Error: VBA patch failed", "Error: fallo VBA");
        public static string ErrZip     => T("Error: invalid file",   "Error: archivo inválido");
        public static string ErrUnknown => T("Error",                  "Error");

        // ── Diálogos ──────────────────────────────────────────────────────────
        public static string DlgFilter      => T("Excel files (*.xlsx;*.xlsm;*.xlam)|*.xlsx;*.xlsm;*.xlam",
                                                  "Archivos Excel (*.xlsx;*.xlsm;*.xlam)|*.xlsx;*.xlsm;*.xlam");
        public static string DlgTitle       => T("Select Excel file(s) to unlock", "Selecciona archivo(s) Excel para desbloquear");
        public static string DlgNoFile      => T("No files loaded. Open a file first.", "No hay archivos cargados. Abre un archivo primero.");
        public static string DlgNoFileTitle => T("No files", "Sin archivos");

        public static string VbaWarning => T(
            "Warning: Unlocking VBA projects is risky.\n" +
            "Always keep a backup before proceeding.\n\n" +
            "After opening the unlocked file, accept all errors,\n" +
            "then save and re-open to finish recovery.",
            "Advertencia: Desbloquear proyectos VBA es riesgoso.\n" +
            "Guarda siempre una copia de seguridad antes.\n\n" +
            "Al abrir el archivo, acepta todos los errores,\n" +
            "guarda y vuelve a abrir para completar la recuperación.");
        public static string VbaWarningTitle => T("VBA Warning", "Advertencia VBA");

        // ── Licencia ──────────────────────────────────────────────────────────
        public static string TbLicense           => T("License",         "Licencia");
        public static string LicFormTitle        => T("License — Excel Unlocker", "Licencia — Excel Unlocker");
        public static string LicFree             => T("Free version", "Versión gratuita");
        public static string LicKeyLabel         => T("Enter your license key:", "Ingresa tu clave de licencia:");
        public static string LicBtnActivate      => T("Activate",    "Activar");
        public static string LicBtnDeactivate    => T("Deactivate",  "Desactivar");
        public static string LicActivating       => T("Activating...", "Activando...");
        public static string LicActivated        => T("License activated for {0}!", "¡Licencia activada para {0}!");
        public static string LicDeactivateConfirm => T("Are you sure you want to deactivate this license?",
                                                       "¿Estás seguro de que deseas desactivar esta licencia?");
        public static string LicErrEmpty         => T("Enter a license key.", "Ingresa una clave de licencia.");
        public static string LicErrFormat        => T("Invalid format. Must be: DCAT-PERM-XXXX-XXXX-XXXX",
                                                       "Formato inválido. Debe ser: DCAT-PERM-XXXX-XXXX-XXXX");
        public static string LicErrNetwork       => T("No internet connection. Internet is required to activate.",
                                                       "Sin conexión a internet. Se requiere internet para activar.");
        public static string LicErrInvalid       => T("Invalid or already used license.", "Licencia inválida o ya utilizada.");
        public static string LicErrNotPerm       => T("Only permanent licenses are accepted.", "Solo se aceptan licencias permanentes.");

        // ── Pro features ──────────────────────────────────────────────────────
        public static string ProTitle     => T("Pro Feature", "Función Pro");
        public static string ProMultiFile => T(
            "Processing multiple files at once requires a Pro license.\n\nActivate your license from the License button in the toolbar.",
            "Procesar múltiples archivos a la vez requiere licencia Pro.\n\nActiva tu licencia desde el botón Licencia en la barra de herramientas.");
        public static string LicProTitle    => T("✦ Pro includes:", "✦ Pro incluye:");
        public static string LicProFeature1 => T("✔  Process multiple files at once", "✔  Procesar múltiples archivos a la vez");
        public static string LicProFeature2 => T("✔  Direct support from the developer", "✔  Soporte directo del desarrollador");

        // ── Footer ────────────────────────────────────────────────────────────
        public static string FooterDev => T("Developed by Jose Galvan", "Desarrollado por Jose Galvan");
    }
}
