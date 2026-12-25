/** The 19 keys of the Datamath II, with the names of the shared test cases. */
export const datamathKeys = [
  '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '.', '+', '-', '×', '÷', '%', '=', 'CE', 'C',
] as const;

export type DatamathKey = (typeof datamathKeys)[number];

export type Operation = '+' | '-' | '×' | '÷';
