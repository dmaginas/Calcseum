/** The 35 keys of the HP-35, with the names of the shared test cases. `↑` is ENTER. */
export const hp35Keys = [
  '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '.', 'CHS', 'EEX', '↑', 'CLx', 'CLR', 'R↓', 'x⇄y',
  '+', '−', '×', '÷', 'x^y', 'log', 'ln', 'e^x', '√x', 'arc', 'sin', 'cos', 'tan', '1/x', 'STO', 'RCL', 'π',
] as const;

export type Hp35Key = (typeof hp35Keys)[number];
