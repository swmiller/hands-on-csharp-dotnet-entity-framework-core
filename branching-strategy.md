# Git Branching Strategy for Course Sections

## Overview

This document describes the branching and tagging strategy used for organizing course sections in this repository.

## Strategy

**Merge-to-Main Approach** - Each section branches from main, gets tagged, then merges back to main before the next section begins:

```
main
 ├─> section-01 (tagged: v1.0-section-01) ──┐
 │                                           ├─> merged back to main
 ├─> section-02 (tagged: v1.0-section-02) ──┤
 │                                           ├─> merged back to main
 ├─> section-03 (tagged: v1.0-section-03) ──┘
 └─> ...
```

## Complete Workflow for Each Section

### Section 1 - Starting Fresh

```bash
# Ensure you're on main and up to date
git checkout main
git pull origin main

# Create and switch to section branch
git checkout -b section-01

# Work on your code and commit as you progress
git add .
git commit -m "Complete section 01: Introduction to EF Core"

# Push branch to remote origin
git push -u origin section-01

# Create an annotated tag for this section
git tag -a v1.0-section-01 -m "Section 01: Introduction to EF Core"

# Push the tag to remote
git push origin v1.0-section-01

# Switch back to main
git checkout main

# Merge the section into main
git merge section-01

# Push updated main to remote
git push origin main
```

### Section 2 and Beyond - Repeat the Process

```bash
# Start next section from updated main
git checkout main
git pull origin main

# Create next section branch
git checkout -b section-02

# Work and commit
git add .
git commit -m "Complete section 02: DbContext and Configuration"

# Push branch
git push -u origin section-02

# Tag the section
git tag -a v1.0-section-02 -m "Section 02: DbContext and Configuration"
git push origin v1.0-section-02

# Merge back to main
git checkout main
git merge section-02
git push origin main
```

## One-Liner Script for Completing a Section

```bash
# After your work is committed on the section branch
git push -u origin section-01 && \
git tag -a v1.0-section-01 -m "Section 01: Introduction to EF Core" && \
git push origin v1.0-section-01 && \
git checkout main && \
git merge section-01 && \
git push origin main
```

## Benefits of This Approach

- **main branch always contains the latest completed work**
- **Section branches remain available for reference**
- **Tags mark exact completion points for each section**
- **Students can follow along by checking out tags or branches**
- **Each section builds progressively on main**

## Useful Commands

```bash
# View all branches (local and remote)
git branch -a

# View all tags
git tag -l

# Go back to specific section state
git checkout v1.0-section-02

# Return to latest code
git checkout main

# Delete old section branches locally (optional, after merging)
git branch -d section-01

# Delete remote section branches (optional)
git push origin --delete section-01
```

## Naming Conventions

- **Branches**: `section-01`, `section-02`, `section-03`, etc.
- **Tags**: `v1.0-section-01`, `v1.0-section-02`, `v1.0-section-03`, etc.
- **Commit messages**: "Complete section XX: [Section Name/Topic]"

## Summary

This approach keeps main as the source of truth while preserving each section's state through tags and branches for easy reference.
