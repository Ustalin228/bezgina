import js from "@eslint/js";

export default [
  {
    ignores: [
      "**/node_modules/**",
      "**/venv/**",
      "**/.venv/**",
      "**/Lib/**",
      "**/site-packages/**",
      "**/dist/**",
      "**/build/**",
      "**/bin/**",
      "**/obj/**",
      "**/.git/**",
      "**/.vs/**",
      "**/.vscode/**"
    ]
  },

  js.configs.recommended,

  {
    files: ["**/*.js", "**/*.jsx"],

    languageOptions: {
      ecmaVersion: "latest",
      sourceType: "script",

      globals: {
        console: "readonly",
        document: "readonly",
        window: "readonly",
        localStorage: "readonly",
        sessionStorage: "readonly",
        fetch: "readonly",
        alert: "readonly",
        confirm: "readonly",
        setTimeout: "readonly",
        clearTimeout: "readonly",
        URLSearchParams: "readonly"
      }
    },

    rules: {
      "no-unused-vars": "warn",
      "no-undef": "warn"
    }
  }
];