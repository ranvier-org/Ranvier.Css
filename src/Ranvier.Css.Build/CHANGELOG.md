---
last_commit_released: 097073e120650f76dcecd527de170fe80410529c
depends_on:
  - ../Ranvier.Css/
updaters:
  - xml:
      file: Ranvier.Css.Build.fsproj
      selector: /Project/PropertyGroup/Version
---

# Changelog

## 0.3.0 - 2026-11-30

### 🐞 Bug Fixes

* *(css)* Preserve split-suffix dynamic inheritance, disambiguate slot hashes, and guard NumericSemantics/Compiler edge cases (#46) ([895aed9](https://github.com/ranvier-org/Ranvier.Css/commit/895aed9460f85c86a3af7cc50277c3de085106a0))

### ⚡ Performance Improvements

* *(css)* Direct StringBuilder writer, canonical numeric fast path, linear grammar emission, streamed View variables, and Dom 0.1.2 (#48) ([5b142c4](https://github.com/ranvier-org/Ranvier.Css/commit/5b142c409fb10798ed10b0dd5691d535dd35de2d))

### 🔗 Dependencies

* `src/Ranvier.Css` updated to 0.4.0

<strong><small>[View changes on Github](https://github.com/ranvier-org/Ranvier.Css/compare/b2bc272d07bb190e4c69d5670283cbef5afd678d..097073e120650f76dcecd527de170fe80410529c)</small></strong>

## 0.2.1 - 2026-11-25

### 🔗 Dependencies

* `src/Ranvier.Css` updated to 0.3.1

<strong><small>[View changes on Github](https://github.com/ranvier-org/Ranvier.Css/compare/b74f6a27f79182593583cdc5ca9dd616dcaa4fbb..b2bc272d07bb190e4c69d5670283cbef5afd678d)</small></strong>

## 0.2.0 - 2026-11-23

### 🐞 Bug Fixes

* *(release)* Pin pre-1.0 versions and unify CSS package cohort ([b74f6a2](https://github.com/ranvier-org/Ranvier.Css/commit/b74f6a27f79182593583cdc5ca9dd616dcaa4fbb))

### 🔗 Dependencies

* `src/Ranvier.Css` updated to 0.3.0

<strong><small>[View changes on Github](https://github.com/ranvier-org/Ranvier.Css/compare/87c566a11897816672927ca9b4e36e682daf37e3..b74f6a27f79182593583cdc5ca9dd616dcaa4fbb)</small></strong>

## 0.1.1 - 2026-11-14

### 🐞 Bug Fixes

* *(css)* Prepare the runtime, bindings and build packages for the stable 0.1.1 release (#17) ([87c566a](https://github.com/ranvier-org/Ranvier.Css/commit/87c566a11897816672927ca9b4e36e682daf37e3))

<strong><small>[View changes on Github](https://github.com/ranvier-org/Ranvier.Css/compare/d4b413b68d4142ef0237552d868dd031b3fe9926..87c566a11897816672927ca9b4e36e682daf37e3)</small></strong>

## 0.1.1-alpha.1 - 2026-10-28

### Fixes

- Initialize trusted publishing from the independent ranvier-org/Ranvier.Css repository.

## 0.1.0-alpha.2
