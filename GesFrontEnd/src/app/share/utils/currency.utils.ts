/** Formatador de valores monetários em reais (pt-BR / BRL). */
export const CURRENCY_FORMATTER = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
});

export const MAX_CURRENCY_DIGITS = 9;

/** Extrai apenas os dígitos monetários em centavos, removendo zeros à esquerda. */
export function extractCurrencyDigits(value: string | null | undefined): string {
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

  return normalized.slice(0, MAX_CURRENCY_DIGITS);
}

/** Formata os dígitos em centavos no padrão monetário brasileiro (BRL). */
export function formatCurrencyInput(value: string | null | undefined): string {
  const digits = extractCurrencyDigits(value);
  if (!digits) {
    return '';
  }

  return CURRENCY_FORMATTER.format(Number(digits) / 100);
}

/** Converte os dígitos em centavos para valor numérico em reais. */
export function parseCurrencyDigitsToReais(value: string | null | undefined): number {
  const digits = extractCurrencyDigits(value);
  if (!digits) {
    return 0;
  }

  return Number(digits) / 100;
}
