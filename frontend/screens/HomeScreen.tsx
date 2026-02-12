import React, {useState, useEffect}from "react";
import {
  View,
  Text,
  TouchableOpacity,
  StyleSheet,
  Alert,
  ActivityIndicator,
} from 'react-native';
import authService from '../services/authService';
import type { User } from '../types/auth.types';

interface HomeScreenProps{
    onLogout: () => void;
}
export default function HomeScreen({onLogout} : HomeScreenProps){
    const [user, setUser] = useState<User | null>(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        loadUserData();
    }, []);

    const loadUserData = async () =>{
        try {
            const userData = await authService.getCurrentUser();
            setUser(userData);
    }catch(error : any){
        Alert.alert('Hata', error.message || 'Kullanıcı bilgisi alınamadı.');
    }finally{
        setLoading(false);
    }
    }

        const handleLogout = async () =>{
            Alert.alert(
                'Çıkış Yap',
                'Çıkış yapmak istediğinızden emin misiniz?',
                [
                   {text : 'İptal', style: 'cancel'},
                   {
                    text: 'Çıkış',
                    style : 'destructive',
                    onPress : async () => {
                        await authService.logout();
                        onLogout();
                    },
                   },
                ]
            );
        };

        if(loading){
            return(
                <View style ={styles.loadingContainer}>
                    <ActivityIndicator size="large" color = "#3498DB" />
                </View>
            );
        }

        return (
            <View style = {styles.container}>
                <View style = {styles.header}>
                    <Text style = {styles.greeting}>Merhaba</Text>
                    <Text style = {styles.userName}>{user?.fullName} || 'Değerli Kullanıcımız'</Text>
                </View>


                <View style = {styles.card}></View>
                <Text style = {styles.cardTitle}>👤 Profil Bilgileri</Text>
                <View style = {styles.infoRow}>
                    <Text style = {styles.label}>Email:</Text> 
                    <Text style = {styles.value}>{user?.email}</Text>
                </View>
                <View style = {styles.infoRow}>
                    <Text style = {styles.label}>Kullanıcı Adı</Text>
                    <Text style = {styles.value}>{user?.userName}</Text>
                </View>

                {user?.age && (
                    <View style={styles.infoRow}>
                    <Text style = {styles.label}>Yaş</Text>
                    <Text style = {styles.value}>{user?.age}</Text>
                </View>
                )}
                <View style = {styles.actionsContainer}>
                    <TouchableOpacity style = {styles.actionButton}>
                        <Text style = {styles.actionButton}>💧</Text>
                        <Text style = {styles.actionText}>Su Kaydet</Text>
                    </TouchableOpacity>
                 
                    <TouchableOpacity style = {styles.actionButton}>
                        <Text style = {styles.actionIcon}>🏃</Text>
                        <Text style = {styles.actionText}>Egzersiz</Text>
                    </TouchableOpacity>
                    
                    <TouchableOpacity style = {styles.actionButton}>
                        <Text style = {styles.actionIcon}>😊</Text>
                        <Text style = {styles.actionText}>Ruh Hali</Text>
                    </TouchableOpacity>
                </View>
                <TouchableOpacity style = {styles.logoutButton} onPress={handleLogout}>
                    <Text style = {styles.logoutButtonText}>🚪 Çıkış Yap</Text>
                </TouchableOpacity>
            </View>
        );
}
const styles = StyleSheet.create({

    container : {
        flex: 1,
        backgroundColor : '#F8F9FA',
        padding : 24
    },
    loadingContainer: {
    flex: 1,
    justifyContent: 'center',
    alignItems: 'center',
    backgroundColor: '#F8F9FA',
    },
    header: {
        marginTop: 40,
        marginBottom: 32,
    },
    greeting: {
        fontSize: 18,
        color: '#7F8C8D',
    },
    userName: {
        fontSize: 32,
        fontWeight: 'bold',
        color: '#2C3E50',
        marginTop: 4,
    },
    card: {
        backgroundColor: '#FFF',
        borderRadius: 16,
        padding: 20,
        marginBottom: 24,
        shadowColor: '#000',
        shadowOffset: { width: 0, height: 2 },
        shadowOpacity: 0.1,
        shadowRadius: 8,
        elevation: 3,
    },
    cardTitle: {
        fontSize: 18,
        fontWeight: 'bold',
        color: '#2C3E50',
        marginBottom: 16,
    },
    infoRow: {
        flexDirection: 'row',
        justifyContent: 'space-between',
        paddingVertical: 8,
        borderBottomWidth: 1,
        borderBottomColor: '#ECF0F1',
    },
    label: {
        fontSize: 14,
        color: '#7F8C8D',
    },
    value: {
        fontSize: 14,
        fontWeight: '600',
        color: '#2C3E50',
    },
    actionsContainer: {
        flexDirection: 'row',
        justifyContent: 'space-between',
        marginBottom: 24,
    },
    actionButton: {
        flex: 1,
        backgroundColor: '#FFF',
        borderRadius: 12,
        padding: 16,
        alignItems: 'center',
        marginHorizontal: 4,
        shadowColor: '#000',
        shadowOffset: { width: 0, height: 2 },
        shadowOpacity: 0.1,
        shadowRadius: 4,
        elevation: 2,
    },
    actionIcon: {
        fontSize: 32,
        marginBottom: 8,
    },
    actionText: {
        fontSize: 12,
        fontWeight: '600',
        color: '#2C3E50',
    },
    logoutButton: {
        backgroundColor: '#E74C3C',
        borderRadius: 12,
        padding: 16,
        alignItems: 'center',
    },
    logoutButtonText: {
        color: '#FFF',
        fontSize: 16,
        fontWeight: 'bold',
    },
});

