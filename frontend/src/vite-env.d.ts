/// <reference types="vite/client" />

interface ImportMetaEnv {
  /** URL base de la API REST, por ejemplo: http://localhost:5080/api */
  readonly VITE_API_URL?: string;
}

interface ImportMeta {
  readonly env: ImportMetaEnv;
}
