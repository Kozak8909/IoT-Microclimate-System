import { useTheme } from '@/theme/ThemeContext'
import { Tabs } from 'expo-router'
import HabitatsIcon from '@/assets/Habitats.svg'
import PresetsIcon from '@/assets/Presets.svg'
import AlertsIcon from '@/assets/Alerts.svg'

export default function TabLayout() {
    const { colors } = useTheme();
    return (
        <Tabs screenOptions={{ tabBarActiveTintColor: colors.secondary, tabBarInactiveTintColor: colors.textMuted }}>
            <Tabs.Screen
                name="habitats"
                options={{
                    title: "Habitats",
                    tabBarIcon: ({ color }) => <HabitatsIcon width={20} height={20} fill={color} />
                }}
            />
            <Tabs.Screen
                name="presets"
                options={{
                    title: "Presets",
                    tabBarIcon: ({ color }) => <PresetsIcon width={20} height={20} fill={color} />
                }}
            />
            <Tabs.Screen
                name="alerts"
                options={{
                    title: "Alerts",
                    tabBarIcon: ({ color }) => <AlertsIcon width={20} height={20} fill={color} />
                }}
            />
        </Tabs>
    )
}