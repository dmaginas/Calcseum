/** The last file that the user selected for an external model. */
export interface KeptFile {
  /** The menu entry with which it was selected. */
  id: string;

  /** Its copy, or the file itself if it could not be copied. */
  file: Promise<File>;
}

/** Holds the file of one model while the page is open. It is in the memory only: nothing may store it or send it. */
export interface FileHolder {
  kept: KeptFile | undefined;
}

export function keepFile(holder: FileHolder, id: string, file: File): void {
  holder.kept = { id, file: copyFile(file) };
}

/** A `File` only points to the disk. The copy keeps the content of the selection, even if the file changes or disappears. */
async function copyFile(file: File): Promise<File> {
  try {
    return new File([await file.arrayBuffer()], file.name, { type: file.type, lastModified: file.lastModified });
  } catch {
    return file; // The model finds that it cannot be read, and can tell the user.
  }
}
