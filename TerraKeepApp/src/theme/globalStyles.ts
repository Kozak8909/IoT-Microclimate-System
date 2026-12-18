import { StyleSheet } from 'react-native';
import { Colors } from './colors';

export type ThemeColors = typeof Colors.light | typeof Colors.dark;

export function createGlobalStyles(colors: ThemeColors) {
    return StyleSheet.create({

    });
}