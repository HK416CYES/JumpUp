using UnityEngine;

public static class EncryptionUtil {
    public static int GetRandomKey() {
        return Random.Range(0, 10000) + 5;
    }

    public static int LockValue(int value, int key) {
        value ^= key % 9;
        value ^= 0xADAD;
        value ^= 1 << 5;
        value += key;
        return value;
    }

    public static int UnLockValue(int value, int key) {
        if (value == 0) return value;
        value -= key;
        value ^= key % 9;
        value ^= 0xADAD;
        value ^= 1 << 5;
        return value;
    }
}