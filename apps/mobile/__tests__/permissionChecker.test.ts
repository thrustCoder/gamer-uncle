import { PermissionChecker, PermissionStatus } from '../utils/permissionChecker';

// Mock Platform with a mutable OS property
let mockPlatformOS = 'ios';

// Mock react-native completely
jest.mock('react-native', () => ({
  Platform: {
    get OS() {
      return mockPlatformOS;
    },
    set OS(value) {
      mockPlatformOS = value;
    },
    select: jest.fn((obj) => obj[mockPlatformOS]),
  },
  PermissionsAndroid: {
    PERMISSIONS: {
      RECORD_AUDIO: 'android.permission.RECORD_AUDIO',
    },
    RESULTS: {
      GRANTED: 'granted',
      DENIED: 'denied',
      NEVER_ASK_AGAIN: 'never_ask_again',
    },
    check: jest.fn(),
    request: jest.fn(),
  },
}));

jest.mock('expo-av', () => ({
  Audio: {
    getPermissionsAsync: jest.fn(),
    requestPermissionsAsync: jest.fn(),
  },
}));

const { PermissionsAndroid } = require('react-native');
const { Audio } = require('expo-av');

describe('PermissionChecker', () => {
  beforeEach(() => {
    jest.clearAllMocks();
  });

  describe('on Android', () => {
    beforeEach(() => {
      mockPlatformOS = 'android';
    });

    it.each([
      [true, 'granted'],
      [false, 'denied'],
    ])('maps a RECORD_AUDIO check of %s to %s', async (checkResult, expected) => {
      PermissionsAndroid.check.mockResolvedValue(checkResult);

      const result = await PermissionChecker.checkPermissions();

      expect(result).toEqual({ microphone: expected });
      expect(PermissionsAndroid.check).toHaveBeenCalledTimes(1);
      expect(PermissionsAndroid.check).toHaveBeenCalledWith('android.permission.RECORD_AUDIO');
    });

    it('reports error when the check throws', async () => {
      PermissionsAndroid.check.mockRejectedValue(new Error('Permission check failed'));

      const result = await PermissionChecker.checkPermissions();

      expect(result.microphone).toBe('error');
    });

    it.each([
      ['granted', true],
      ['denied', false],
      ['never_ask_again', false],
    ])('maps a %s request result to %s', async (requestResult, expected) => {
      PermissionsAndroid.request.mockResolvedValue(requestResult);

      const result = await PermissionChecker.requestMicrophonePermission();

      expect(result).toBe(expected);
      expect(PermissionsAndroid.request).toHaveBeenCalledWith(
        'android.permission.RECORD_AUDIO',
        expect.objectContaining({ title: 'Microphone Permission' })
      );
    });

    it('returns false when the request throws', async () => {
      PermissionsAndroid.request.mockRejectedValue(new Error('Permission request failed'));

      await expect(PermissionChecker.requestMicrophonePermission()).resolves.toBe(false);
    });
  });

  describe('on iOS', () => {
    beforeEach(() => {
      mockPlatformOS = 'ios';
    });

    it.each(['granted', 'denied', 'undetermined'])(
      'reports the %s status without prompting',
      async (status) => {
        Audio.getPermissionsAsync.mockResolvedValue({ status });

        const result = await PermissionChecker.checkPermissions();

        expect(result).toEqual({ microphone: status });
        expect(Audio.requestPermissionsAsync).not.toHaveBeenCalled();
      }
    );

    it('reports error when the check throws', async () => {
      Audio.getPermissionsAsync.mockRejectedValue(new Error('unavailable'));

      const result = await PermissionChecker.checkPermissions();

      expect(result.microphone).toBe('error');
    });

    it.each([true, false])('returns the request result (%s)', async (granted) => {
      Audio.requestPermissionsAsync.mockResolvedValue({ granted });

      await expect(PermissionChecker.requestMicrophonePermission()).resolves.toBe(granted);
    });

    it('returns false when the request throws', async () => {
      Audio.requestPermissionsAsync.mockRejectedValue(new Error('Device not found'));

      await expect(PermissionChecker.requestMicrophonePermission()).resolves.toBe(false);
    });
  });

  describe('getPermissionStatusText', () => {
    it('formats the microphone status', () => {
      const status: PermissionStatus = { microphone: 'denied' };

      expect(PermissionChecker.getPermissionStatusText(status)).toBe('Mic: denied');
    });
  });
});
