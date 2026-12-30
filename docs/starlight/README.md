# Hyperbee Collections docs site

Renders the Markdown in `docs/site` with [Starlight](https://starlight.astro.build/).
Edit pages there. This folder holds only the theme and build setup.

## Run it locally

Requires Node 22.23.4 or later.

```bash
cd docs/starlight
npm ci
npm run dev
```

Open http://localhost:4321/hyperbee.collections/. Pages reload as you edit.
Restart the server after changing `title`, `parent`, or `nav_order`, because the sidebar is built at startup.

Search works only in a production build:

```bash
npm run build
npm run preview
```

## Add a page

Add a Markdown file under `docs/site` with this front matter:

```yaml
---
title: My Page
description: One sentence that says what the page answers.
parent: Reference   # a group in the sidebar, Guide or Reference, or the title of a parent page
nav_order: 5
---
```

The build fails if `title` or `description` is missing, or if `parent` is not a group or a page.
The groups are listed in `sidebar.mjs`.

A page in Reference starts with usage examples, followed by the signatures.

## Dependency overrides

`package.json` overrides `css-select`, `css-what` and `domutils` because `svgo`, which Astro uses, asks for older versions with known security advisories.
Remove the overrides once `svgo` depends on `css-what` 8.1.0 or later and `css-select` 7 or later.

## AI and search discovery

`llms.txt` is generated on every build from `docs/site/llms-intro.txt` and each page's title and description.
Edit `llms-intro.txt` when the install steps or main API change.

Pushing to `main` publishes the site through `.github/workflows/deploy-gh-pages.yml`.
