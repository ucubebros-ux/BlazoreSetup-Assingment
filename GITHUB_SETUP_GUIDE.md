# GitHub Repository Setup Guide for EventEase

This guide will help you create a public GitHub repository for the EventEase Blazor application and push your code.

## Prerequisites

- GitHub account (create at https://github.com if needed)
- Git installed on your computer
- The project is already initialized locally with git

## Step-by-Step Instructions

### Step 1: Create a New Repository on GitHub

1. **Sign in to GitHub**
   - Go to https://github.com and sign in with your account

2. **Create New Repository**
   - Click the **"+"** icon in the top-right corner
   - Select **"New repository"** from the dropdown menu

3. **Configure Repository Settings**
   - **Repository name**: `EventEase` (or `EventEase-App`)
   - **Description**: Enter: `A comprehensive event management application built with Blazor WebAssembly and Microsoft Copilot`
   - **Visibility**: Select **Public** (so others can access and review your code)
   - **Initialize repository**:
     - ✓ Check "Add a README file" (optional, we already have one)
     - ✓ Check "Add .gitignore" (we already have one)
     - ✓ Choose "License" if desired (MIT is recommended for educational projects)

4. **Create Repository**
   - Click **"Create repository"** button

### Step 2: Add Remote and Push Code

After creating the repository, GitHub will provide you with commands. Follow these steps:

1. **Open PowerShell/Command Prompt**
   - Navigate to your project directory:

   ```powershell
   cd "C:\Users\User\Desktop\BlazorSetup Project"
   ```

2. **Add Remote Repository**
   - Replace `YOUR_USERNAME` with your GitHub username:

   ```powershell
   git remote add origin https://github.com/YOUR_USERNAME/EventEase.git
   ```

   - Verify the remote was added:

   ```powershell
   git remote -v
   ```

3. **Rename Branch to Main (Optional but Recommended)**

   ```powershell
   git branch -M main
   ```

4. **Push Code to GitHub**
   - First time push (will ask for authentication):

   ```powershell
   git push -u origin main
   ```

   - You may need to authenticate:
     - If using HTTPS: Enter your GitHub username and personal access token
     - If using SSH: Make sure SSH keys are configured

### Step 3: Verify Your Repository

1. Go to your GitHub repository URL:
   - `https://github.com/YOUR_USERNAME/EventEase`

2. **Verify Contents**
   - ✓ All Blazor components should be visible
   - ✓ README.md should display with full documentation
   - ✓ COPILOT_SUMMARY.md should show Copilot assistance details
   - ✓ .gitignore should prevent bin/obj from being tracked
   - ✓ All 23 files should be committed

### Step 4: Create GitHub Authentication Token (If Needed)

If you're getting authentication errors:

1. **Create Personal Access Token**
   - Go to GitHub settings: https://github.com/settings/tokens
   - Click "Generate new token" → "Generate new token (classic)"
   - Give it a name: `EventEase-Repo`
   - Select scopes: Check `repo` (full control)
   - Click "Generate token"
   - **Copy the token immediately** (you won't see it again)

2. **Use Token for Authentication**
   - When Git prompts for password, paste the token instead

### Step 5: Share Your Repository

Once pushed, you can share your repository URL with reviewers:

**Your Repository URL**:

```
https://github.com/YOUR_USERNAME/EventEase
```

**Direct Links for Review**:

- **Main Code**: https://github.com/YOUR_USERNAME/EventEase/tree/main
- **Components**: https://github.com/YOUR_USERNAME/EventEase/tree/main/Components
- **Pages**: https://github.com/YOUR_USERNAME/EventEase/tree/main/Pages
- **README**: https://github.com/YOUR_USERNAME/EventEase/blob/main/README.md
- **Copilot Summary**: https://github.com/YOUR_USERNAME/EventEase/blob/main/COPILOT_SUMMARY.md

## Troubleshooting

### Issue: "Permission denied (publickey)"

**Solution**: Set up SSH keys or use HTTPS with personal access token

### Issue: "fatal: remote origin already exists"

**Solution**: Remove existing remote first

```powershell
git remote remove origin
```

### Issue: "fatal: Not a git repository"

**Solution**: Ensure you're in the correct directory

```powershell
cd "C:\Users\User\Desktop\BlazorSetup Project"
git status
```

### Issue: Files not pushing

**Solution**: Check git status and add files again

```powershell
git status
git add .
git commit -m "Commit message"
git push origin main
```

## Grading Submission Instructions

When submitting for peer grading:

1. **Copy Your Repository URL**
   - Format: `https://github.com/YOUR_USERNAME/EventEase`

2. **Provide Complete Information**
   - GitHub Repository URL
   - Brief summary of features implemented
   - Link to COPILOT_SUMMARY.md for Copilot assistance details

3. **Ensure Repository is Public**
   - Verify reviewers can access without authentication
   - Check Settings → General → Repository visibility = Public

## What Graders Will Evaluate

Your repository should demonstrate:

✅ **GitHub Repository Created** (5 pts)

- Public repository visible to reviewers
- All project files committed
- Proper .gitignore configuration

✅ **Event Card Component** (5 pts)

- Two-way data binding implementation
- EventCard.razor component
- Proper parameter passing
- Edit functionality

✅ **Routing Functionality** (5 pts)

- Multiple pages with proper routing
- Navigation between pages works
- Route parameters implemented
- Error handling for invalid routes

✅ **Performance & Optimization** (5 pts)

- Input validation implemented
- Error handling for validation failures
- Efficient data retrieval (LINQ optimization)
- Smooth performance with events list

✅ **Advanced Features** (5 pts)

- Registration Form with validation
- User Session state management
- Attendance Tracker functionality
- All integrated and working

✅ **Copilot Summary** (5 pts)

- COPILOT_SUMMARY.md documentation
- Clear description of Copilot assistance at each step
- Evidence of iterative development
- Professional documentation

## Complete Checklist Before Submitting

- [ ] Project runs without errors
- [ ] All components are functional
- [ ] Git repository is initialized locally
- [ ] Files are committed with clear message
- [ ] GitHub repository is created and public
- [ ] Code is pushed to GitHub
- [ ] Repository URL is accessible
- [ ] All documentation is in place (README.md, COPILOT_SUMMARY.md)
- [ ] Project structure is organized and professional
- [ ] No sensitive information in repository
- [ ] .gitignore prevents binary files from being committed

## Quick Command Reference

```powershell
# Navigate to project
cd "C:\Users\User\Desktop\BlazorSetup Project"

# Initialize git (already done)
git init

# Add all files
git add .

# Commit changes
git commit -m "Initial commit: EventEase application"

# Add GitHub remote (replace USERNAME)
git remote add origin https://github.com/USERNAME/EventEase.git

# Push to GitHub
git push -u origin main

# Check status
git status

# View commit history
git log --oneline
```

## Additional Resources

- **GitHub Documentation**: https://docs.github.com
- **Git Tutorial**: https://git-scm.com/doc
- **Blazor Documentation**: https://learn.microsoft.com/en-us/aspnet/core/blazor
- **Markdown Guide**: https://www.markdownguide.org

---

**Need Help?**
If you encounter issues, refer to:

1. The troubleshooting section above
2. GitHub's help documentation
3. Git documentation
4. Check repository settings are correct

Once your repository is set up and pushed, you're ready to submit for peer grading!
