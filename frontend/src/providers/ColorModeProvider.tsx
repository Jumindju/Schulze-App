import {
  createContext,
  useContext,
  useEffect,
  useState,
  type PropsWithChildren,
} from "react";

type Palette = "forest" | "purple";
const PALETTE_KEY = "schulze.color.palette";

type Mode = "system" | "light" | "dark";
const MODE_KEY = "schulze.color.mode";

type ColorModeValue = {
  palette: Palette;
  setPalette: (palette: Palette) => void;
  mode: Mode;
  setMode: (mode: Mode) => void;
};

const ColorModeContext = createContext<ColorModeValue | null>(null);

function readPreference<T extends string>(
  key: string,
  choices: readonly T[],
  fallback: T
): T {
  const saved = localStorage.getItem(key);
  return choices.find((choice) => choice === saved) ?? fallback;
}

export function ColorModeProvider({ children }: PropsWithChildren) {
  const [palette, setPalette] = useState<Palette>(() =>
    readPreference(PALETTE_KEY, ["forest", "purple"], "forest")
  );

  const [mode, setMode] = useState<Mode>(() =>
    readPreference(MODE_KEY, ["system", "light", "dark"], "system")
  );

  useEffect(() => {
    const root = document.documentElement;
    const systemMode = window.matchMedia("(prefers-color-scheme: dark)");

    root.dataset.palette = palette;

    const applyMode = () => {
      root.dataset.mode =
        mode === "system" ? (systemMode.matches ? "dark" : "light") : mode;
    };

    applyMode();
    localStorage.setItem(PALETTE_KEY, palette);
    localStorage.setItem(MODE_KEY, mode);

    if (mode === "system") {
      systemMode.addEventListener("change", applyMode);
    }

    return () => systemMode.removeEventListener("change", applyMode);
  });

  return (
    <ColorModeContext.Provider value={{ palette, setPalette, mode, setMode }}>
      {children}
    </ColorModeContext.Provider>
  );
}

export function useColorMode() {
  const context = useContext(ColorModeContext);

  if (!context) {
    throw new Error("useColorMode must be used within ColorModeProvider");
  }

  return context;
}
