export default {
  extends: ["stylelint-config-standard"],
  ignoreFiles: ["node_modules/**", "bin/**", "obj/**", "wwwroot/**"],
  // Blazor rewrites ::deep before these selectors reach the browser.
  overrides: [
    { files: ["**/*.razor.css"], rules: { "selector-no-invalid": null } },
  ],
  rules: {
    "selector-pseudo-element-no-unknown": [
      true,
      { ignorePseudoElements: ["deep"] },
    ],
    "no-descending-specificity": null,
  },
};
