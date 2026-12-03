export const MAX_PHONE_DIGITS = 11;

/** Extrai apenas os dígitos do telefone, limitando ao máximo de 11 números. */
export function extractPhoneDigits(value: string | null | undefined): string {
  if (!value) {
    return '';
  }
  return value.replace(/\D/g, '').slice(0, MAX_PHONE_DIGITS);
}

/** Formata um telefone no padrão (XX) X XXXX-XXXX com até 11 dígitos. */
export function formatPhone(value: string | null | undefined): string {
  const digits = extractPhoneDigits(value);
  if (!digits) {
    return '';
  }
  if (digits.length <= 2) {
    return `(${digits}`;
  }
  if (digits.length === 3) {
    return `(${digits.slice(0, 2)}) ${digits.slice(2)}`;
  }
  if (digits.length <= 7) {
    return `(${digits.slice(0, 2)}) ${digits.slice(2, 3)} ${digits.slice(3)}`;
  }
  return `(${digits.slice(0, 2)}) ${digits.slice(2, 3)} ${digits.slice(3, 7)}-${digits.slice(7)}`;
}
