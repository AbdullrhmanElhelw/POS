/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ["./Components/**/*.{razor,cs,html}"],
  theme: {
    extend: {
      boxShadow: {
        card: '0 1px 2px rgb(15 23 42 / 0.04), 0 4px 16px -4px rgb(15 23 42 / 0.06)',
        lift: '0 8px 30px -6px rgb(15 23 42 / 0.18)',
      },
      colors: {
        slate: {
          900: "#202A44",
        },
        brand: {
          50: "#FAF6F0",
          100: "#F2E8D8",
          500: "#F07863",
          600: "#C84D3A",
          700: "#A23D30",
          900: "#202A44",
        },
      },
    },
  },
  plugins: [],
};
