For Question 1, I developed a NovBank Branch Transaction Tracker that allows users to enter the number of bank branches
and record the transactions made by each branch. I created a two-dimensional array to store the transaction amounts, 
with rows representing branches and columns representing transactions. I used nested for loops to collect the transaction information 
and performed calculations to determine the total transaction amount for each branch. I also implemented validation to identify negative transaction amounts 
and used exception handling (try, catch and finally) to manage errors such as invalid input and numbers that are too large.
For Question 2, I developed a GreenRoots Produce Management System that allows users to manage produce stored in different depot sections. 
I created a Produce class to store information such as the product name, weight and category, and a Depot class to manage the storage sections. 
I used a Dictionary to organise the three depot sections and Lists to store multiple produce items in each section. 
I implemented a capacity limit of four items per section and created methods to add produce and display the inventory. 
I also developed a menu system using a do-while loop and switch statement to allow users to add produce, view the inventory or exit the system.
For Question 3, I developed a browser history management system using a manually implemented Stack data structure.
I created a HistoryEntry class to store website information, including the URL, page title and visit time. 
I then created an ArrayStack class using an array instead of C#'s built-in Stack data structure. I implemented different stack operations, including Push() to
add entries, Pop() to remove the most recent entry, Peek() to view the top entry, 
IsEmpty() to check whether the stack is empty and Size() to determine the number of stored entries. 
I also implemented dynamic resizing to double the array capacity when it becomes full. Finally, 
I added twelve website entries to test the different operations and demonstrate the Last In, First Out (LIFO) principle.
For Question 4, I developed a browser history management system using a Binary Search Tree (BST). 
I created a HistoryEntry class to store website information and a BSTNode class to represent each node in the tree, 
containing a history entry and references to its left and right children.
I then implemented a BinarySearchTree class to manage the website entries according to their URLs in alphabetical order.
I created different methods, including Insert() to add websites, Search() to find specific URLs, Delete() to remove entries, 
InOrder() to display the browsing history alphabetically and Height() to calculate the height of the tree. 
Finally, I added ten website entries and tested the different operations to demonstrate how a Binary Search Tree organises and manages data.
