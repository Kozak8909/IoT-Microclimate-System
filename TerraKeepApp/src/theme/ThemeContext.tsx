import React, { createContext, useContext, useState, useMemo } from 'react';
import { Appearance, useColorScheme } from 'react-native';
import { StatusBar } from 'expo-status-bar';
import { DefaultTheme, DarkTheme, ThemeProvider } from 'expo-router';
import { Colors } from './colors';

type ThemeSelection = "auto" | "light" | "dark";
type ResolvedTheme = "light" | "dark";
type ThemeContextType = {
    themeSelection: ThemeSelection;
    scheme: ResolvedTheme;
    colors: typeof Colors.light | typeof Colors.dark;
    setSelection: (selection: ThemeSelection) => void;
}

const ThemeContext = createContext<ThemeContextType | null>(null);

export const RootThemeProvider = ({ children }: { children: React.ReactNode }) => {
    const systemScheme = useColorScheme();
    const [themeSelection, setThemeSelection] = useState<ThemeSelection>("auto");
    const setSelection = (selection: ThemeSelection) => {
        setThemeSelection(selection);
        Appearance.setColorScheme(selection);
    }
    const scheme: ResolvedTheme = themeSelection === "auto" ? (systemScheme === null ? "dark" : systemScheme) : themeSelection;
    const colors = scheme === "dark" ? Colors.dark : Colors.light;
    const navTheme = useMemo(() => {
        const base = scheme === "dark" ? DarkTheme : DefaultTheme;
        return {
            ...base,
            colors: {
                ...base.colors,
                background: colors.background,
                card: colors.card,
                text: colors.text,
                border: colors.border,
                notification: colors.notification,
            }
        }
    }, [scheme, colors])
    const value: ThemeContextType = useMemo(
        () => ({ themeSelection, scheme, colors, setSelection }),
        [themeSelection, scheme, colors]
    );
    return (
        <ThemeContext.Provider value={value}>
            <StatusBar style={scheme === "dark" ? "light" : "dark"} />
            <ThemeProvider value={navTheme}>{children}</ThemeProvider>
        </ThemeContext.Provider>
    );
}

export const useTheme = () => {
    const ctx = useContext(ThemeContext);
    if (!ctx) {
        throw new Error("useTheme must be used within RootThemeProvider");
    }
    return ctx;
}