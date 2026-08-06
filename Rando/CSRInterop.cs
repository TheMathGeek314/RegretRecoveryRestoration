using ConnectionSettingsRando;

namespace RegretRecoveryRestoration {
    internal class CSRInterop {
        public static void Hook() {
            CSR.Register(
                RegretRecoveryRestoration.instance.GetName(),
                () => RegretRecoveryRestoration.globalSettings,
                s => SettingsRandomizer.CopyTo(s, RegretRecoveryRestoration.globalSettings)
            );
        }
    }
}
