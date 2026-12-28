import { PermissionsAndroid, Platform } from 'react-native';
import { Audio } from 'expo-av';

export interface PermissionStatus {
  microphone: 'granted' | 'denied' | 'undetermined' | 'error';
}

export class PermissionChecker {
  static async checkPermissions(): Promise<PermissionStatus> {
    const result: PermissionStatus = {
      microphone: 'undetermined'
    };

    try {
      if (Platform.OS === 'android') {
        const micStatus = await PermissionsAndroid.check(PermissionsAndroid.PERMISSIONS.RECORD_AUDIO);
        result.microphone = micStatus ? 'granted' : 'denied';
      } else {
        const { status } = await Audio.getPermissionsAsync();
        result.microphone = status;
      }
    } catch (error) {
      console.error('Permission check failed:', error);
      result.microphone = 'error';
    }

    return result;
  }

  static async requestMicrophonePermission(): Promise<boolean> {
    try {
      if (Platform.OS === 'android') {
        const granted = await PermissionsAndroid.request(
          PermissionsAndroid.PERMISSIONS.RECORD_AUDIO,
          {
            title: 'Microphone Permission',
            message: 'Gamer Uncle needs access to your microphone for voice chat.',
            buttonNeutral: 'Ask Me Later',
            buttonNegative: 'Cancel',
            buttonPositive: 'OK',
          }
        );
        return granted === PermissionsAndroid.RESULTS.GRANTED;
      } else {
        const { granted } = await Audio.requestPermissionsAsync();
        return granted;
      }
    } catch (error) {
      console.error('Permission request failed:', error);
      return false;
    }
  }

  static getPermissionStatusText(status: PermissionStatus): string {
    return `Mic: ${status.microphone}`;
  }
}

export default PermissionChecker;