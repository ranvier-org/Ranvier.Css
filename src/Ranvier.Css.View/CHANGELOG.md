---
last_commit_released: 33c1f4c93a21fa065955b384adea2a1f6c6c3683
include:
  - ../../Directory.Build.props
depends_on:
  - ../Ranvier.Css/
updaters:
  - xml:
      file: Ranvier.Css.View.fsproj
      selector: /Project/PropertyGroup/Version
---

# Changelog

## 0.4.1 - 2026-11-30

### 🐞 Bug Fixes

* *(deps)* Upgrade Ranvier.View to 0.9.0 (#51) ([33c1f4c](https://github.com/ranvier-org/Ranvier.Css/commit/33c1f4c93a21fa065955b384adea2a1f6c6c3683))

<strong><small>[View changes on Github](https://github.com/ranvier-org/Ranvier.Css/compare/097073e120650f76dcecd527de170fe80410529c..33c1f4c93a21fa065955b384adea2a1f6c6c3683)</small></strong>

## 0.4.0 - 2026-11-30

### 🐞 Bug Fixes

* *(deps)* Upgrade Ranvier.View to 0.8.0 (#49) ([097073e](https://github.com/ranvier-org/Ranvier.Css/commit/097073e120650f76dcecd527de170fe80410529c))

### ⚡ Performance Improvements

* *(css)* Direct StringBuilder writer, canonical numeric fast path, linear grammar emission, streamed View variables, and Dom 0.1.2 (#48) ([5b142c4](https://github.com/ranvier-org/Ranvier.Css/commit/5b142c409fb10798ed10b0dd5691d535dd35de2d))

### 🔗 Dependencies

* `src/Ranvier.Css` updated to 0.4.0

<strong><small>[View changes on Github](https://github.com/ranvier-org/Ranvier.Css/compare/b2bc272d07bb190e4c69d5670283cbef5afd678d..097073e120650f76dcecd527de170fe80410529c)</small></strong>

## 0.3.2 - 2026-11-25

### 🔗 Dependencies

* `src/Ranvier.Css` updated to 0.3.1

<strong><small>[View changes on Github](https://github.com/ranvier-org/Ranvier.Css/compare/67b55b313953755db3c8b27b68515dbf1af009df..b2bc272d07bb190e4c69d5670283cbef5afd678d)</small></strong>

## 0.3.1 - 2026-11-23

### 🐞 Bug Fixes

* *(view)* Align Ranvier.View floor to 0.4.0 ([67b55b3](https://github.com/ranvier-org/Ranvier.Css/commit/67b55b313953755db3c8b27b68515dbf1af009df))

<strong><small>[View changes on Github](https://github.com/ranvier-org/Ranvier.Css/compare/b74f6a27f79182593583cdc5ca9dd616dcaa4fbb..67b55b313953755db3c8b27b68515dbf1af009df)</small></strong>

## 0.3.0 - 2026-11-23

### 🐞 Bug Fixes

* *(release)* Pin pre-1.0 versions and unify CSS package cohort ([b74f6a2](https://github.com/ranvier-org/Ranvier.Css/commit/b74f6a27f79182593583cdc5ca9dd616dcaa4fbb))

### 🔗 Dependencies

* `src/Ranvier.Css` updated to 0.3.0

<strong><small>[View changes on Github](https://github.com/ranvier-org/Ranvier.Css/compare/0b74916d1f4b8bbe16dd7e79a2d71c15d4b8b10e..b74f6a27f79182593583cdc5ca9dd616dcaa4fbb)</small></strong>

## 0.2.0 - 2026-11-19

### 🚀 Features

* *(view)* Let a host read the definitions of the classes CssView applies (#32) ([0b74916](https://github.com/ranvier-org/Ranvier.Css/commit/0b74916d1f4b8bbe16dd7e79a2d71c15d4b8b10e))

<strong><small>[View changes on Github](https://github.com/ranvier-org/Ranvier.Css/compare/eb4422e7d8a3cf2f401a5713ac85248aed112870..0b74916d1f4b8bbe16dd7e79a2d71c15d4b8b10e)</small></strong>

## 0.1.1 - 2026-11-14

### 🐞 Bug Fixes

* *(deps)* Build Ranvier.Css.View against stable Ranvier.View 0.1.49 and Ranvier.View.Dsl (#22) ([eb4422e](https://github.com/ranvier-org/Ranvier.Css/commit/eb4422e7d8a3cf2f401a5713ac85248aed112870))

<strong><small>[View changes on Github](https://github.com/ranvier-org/Ranvier.Css/compare/d4b413b68d4142ef0237552d868dd031b3fe9926..eb4422e7d8a3cf2f401a5713ac85248aed112870)</small></strong>

## 0.1.1-alpha.1 - 2026-10-28

### Fixes

- Initialize trusted publishing from the independent ranvier-org/Ranvier.Css repository.

## 0.1.0-alpha.2
