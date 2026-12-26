---
title: Browser snippets
summary: Small scripts you save in the browser's Sources tab and run on any page.
image: /images/covers/concepts-browser-dev-snippets.webp
imageLight: /images/covers/concepts-browser-dev-snippets.light.webp
published: false
---

Paste a script into the browser console and it's gone when you need it again. A snippet stays.

You author it in the Sources tab of the dev tools, the browser saves it there, and after that you can run it on any page you open.

Two things they're good for:

- Altering a page, such as its content or how it looks.
- Extracting data from it.

This one lists every link on the page:

```js
console.table(
  [...document.querySelectorAll("a[href]")].map((a) => ({
    text: a.textContent.trim(),
    href: a.href,
  }))
);
```

A snippet runs with the page's own access, the same as the console does. So if somebody else wrote it, read it first.

The [Edge docs](https://learn.microsoft.com/en-us/microsoft-edge/devtools-guide-chromium/javascript/snippets) show where everything is.
