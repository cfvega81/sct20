export class Encryption {
  async encrypt(text: string): Promise<string> {
    const buffer = window.atob(this.publicKey);
    const buffer2 = this.str2ab(buffer);
    const rsaOptions = {
      name: "RSA-OAEP",
      modulusLength: 4096,
      hash: "SHA-256",
    };
    const key = await window.crypto.subtle.importKey(
      "spki",
      buffer2,
      rsaOptions,
      true,
      ["encrypt"]
    );
    const textBuffer = new TextEncoder().encode(text);
    const abuffer = await window.crypto.subtle.encrypt(
      rsaOptions,
      key,
      textBuffer
    );
    return this.ab2b64(abuffer);
  }

  str2ab(str) {
    const buf = new ArrayBuffer(str.length);
    const bufView = new Uint8Array(buf);
    for (let i = 0, strLen = str.length; i < strLen; i++) {
      bufView[i] = str.charCodeAt(i);
    }
    return buf;
  }

  b642ab(base64) {
    const binary_string = window.atob(base64);
    const len = binary_string.length;
    const bytes = new Uint8Array(len);
    for (let i = 0; i < len; i++) {
      bytes[i] = binary_string.charCodeAt(i);
    }
    return bytes.buffer;
  }

  ab2b64(buffer) {
    let binary = "";
    const bytes = new Uint8Array(buffer);
    const len = bytes.byteLength;
    for (let i = 0; i < len; i++) {
      binary += String.fromCharCode(bytes[i]);
    }
    return window.btoa(binary);
  }

  publicKey = ``;
}
