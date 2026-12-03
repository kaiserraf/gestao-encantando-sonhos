import { extractPhoneDigits, formatPhone } from './phone.utils';

describe('phone.utils', () => {
  describe('extractPhoneDigits', () => {
    it('deve remover caracteres não numéricos e limitar a 11 dígitos', () => {
      expect(extractPhoneDigits('(11) 9 8888-7777')).toBe('11988887777');
      expect(extractPhoneDigits('11988887777999')).toBe('11988887777');
      expect(extractPhoneDigits('abc12d34')).toBe('1234');
      expect(extractPhoneDigits('')).toBe('');
      expect(extractPhoneDigits(null)).toBe('');
    });
  });

  describe('formatPhone', () => {
    it('deve formatar progressivamente no padrão (XX) X XXXX-XXXX', () => {
      expect(formatPhone('')).toBe('');
      expect(formatPhone('1')).toBe('(1');
      expect(formatPhone('11')).toBe('(11');
      expect(formatPhone('119')).toBe('(11) 9');
      expect(formatPhone('1198')).toBe('(11) 9 8');
      expect(formatPhone('1198888')).toBe('(11) 9 8888');
      expect(formatPhone('11988887')).toBe('(11) 9 8888-7');
      expect(formatPhone('11988887777')).toBe('(11) 9 8888-7777');
    });

    it('deve ignorar dígitos além do limite de 11 números', () => {
      expect(formatPhone('119888877771234')).toBe('(11) 9 8888-7777');
    });
  });
});
