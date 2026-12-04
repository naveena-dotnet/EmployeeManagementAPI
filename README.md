Steps to Push Existing Code to GitHub
1. Create a .gitignore file: Create a text file named .gitignore in the project root folder and add the required files and folders to ignore, such as bin/, obj/, .vs/, *.user, *.suo, .env, and appsettings.Development.json.

2. Open the Terminal: Open the terminal in Visual Studio or VS Code in your project folder.

3. Initialize Git: Run git init to initialize a Git repository in the project folder.

4. Check Git Status: Run git status to check the untracked and modified files in the project.

5. Add Files: Run git add . to add all files, except those excluded by .gitignore, to the staging area.

6. Commit Changes: Run git commit -m "Initial commit - Employee Management API" to save the staged changes in Git.

7. Connect to GitHub: Run git remote add origin https://github.com/naveena-dotnet/EmployeeManagementAPI.git to connect the local repository to the GitHub repository.

8. Rename the Branch: Run git branch -M main to rename the current branch to main.

9. Push Code to GitHub: Run git push -u origin main to upload the committed code to GitHub.

10. Verify the Upload: Open your GitHub repository in the browser and check whether your project files have been uploaded successfully.



Fork SetUp :
Clone Repo 
Open Sln file in file explorer