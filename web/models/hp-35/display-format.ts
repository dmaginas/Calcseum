import { digits, type Hp35Number, isZero } from './number';

/** Ten digits and the decimal point, which has its own position. */
const mantissaWidth = digits + 1;

/** The exponent carries its sign separately, because an entry can show `-00`. */
export interface DisplayedExponent {
  isNegative: boolean;
  magnitude: number;
}

/** The usual form of a result in the 15 positions of the display. */
export function format(number: Hp35Number): string {
  const { isNegative, exponent } = number;
  if (isZero(number)) {
    return compose(isNegative, '0.');
  }

  const text = number.mantissa.toString();
  if (exponent >= 0 && exponent < digits) {
    return compose(isNegative, insertPoint(text, exponent + 1));
  }

  switch (exponent) {
    case -1:
      return compose(isNegative, insertPoint(text, 0));
    case -2:
      // Only ten places fit after the point, so the last digit is cut off.
      return compose(isNegative, insertPoint(`0${text.slice(0, -1)}`, 0));
    default:
      return compose(isNegative, insertPoint(text, 1), { isNegative: exponent < 0, magnitude: Math.abs(exponent) });
  }
}

/** Puts the parts at their positions: sign, mantissa, exponent sign, two exponent digits. */
export function compose(isNegative: boolean, mantissa: string, exponent?: DisplayedExponent): string {
  const exponentText = exponent
    ? (exponent.isNegative ? '-' : ' ') + exponent.magnitude.toString().padStart(2, '0')
    : '   ';
  return (isNegative ? '-' : ' ') + mantissa.padEnd(mantissaWidth) + exponentText;
}

function insertPoint(text: string, index: number): string {
  return `${text.slice(0, index)}.${text.slice(index).replace(/0+$/, '')}`;
}
