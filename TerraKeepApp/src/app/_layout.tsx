import { Stack } from 'expo-router';
import { RootThemeProvider } from '@/theme/ThemeContext';

export default function RootLayout() {
  return (
    <RootThemeProvider>
      <Stack>
        <Stack.Screen name="(tabs)" options={{ headerShown: false }} />
      </Stack>
    </RootThemeProvider>
  );
}
