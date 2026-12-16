export const MAX_CONVERSION_DIGITS = 9;

/** Extrai apenas os dígitos do fator de conversão (décimos), removendo zeros à esquerda. */
export function extractConversionFactorDigits(value: string | null | undefined): string {
  if (!value) {
    return '';
  }

  const rawDigits = value.replace(/\D/g, '');
  if (rawDigits === '') {
    return '';
  }

  const normalized = rawDigits.replace(/^0+/, '');
  if (normalized === '') {
    return '0';
  }

  return normalized.slice(0, MAX_CONVERSION_DIGITS);
}

/** Formata os dígitos do fator de conversão com 1 casa decimal da direita para a esquerda. */
export function formatConversionFactorInput(value: string | null | undefined): string {
  const digits = extractConversionFactorDigits(value);
  if (!digits) {
    return '';
  }

  const padded = digits.padStart(2, '0');
  return `${padded.slice(0, -1)},${padded.slice(-1)}`;
}

/** Converte os dígitos do fator de conversão para número decimal (em gramas). */
export function parseConversionFactorDigits(value: string | null | undefined): number {
  const digits = extractConversionFactorDigits(value);
  if (!digits) {
    return 0;
  }

  return Number(digits) / 10;
}
