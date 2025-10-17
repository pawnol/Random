'''
GUI Interface and Main
'''

import tkinter

class gui_interface(tkinter.Tk):
    def __init__(self, width, height):
        super().__init__()
        self.setup(width, height)
    
    def setup(self, width, height):
        '''
        Initialize all the controls in the application.
        '''
        self.geometry(str(width) + "x" + str(height))

        self.label_grid = []
        for j in range(0, 4):
            row = []
            for i in range(0, 4):
                row.append(tkinter.Label(self, text="0", font=("Monospace", 36)))
                row[i].grid(row=j, column=i)
            self.label_grid.append(row)
        self.bind('<Key-Up>', self.up_pressed)
        self.bind('<Key-Down>', self.down_pressed)
        self.bind('<Key-Left>', self.left_pressed)
        self.bind('<Key-Right>', self.right_pressed)
    
    def up_pressed(self, event):
        print("up")

    def down_pressed(self, event):
        print("down")

    def left_pressed(self, event):
        print("left")

    def right_pressed(self, event):
        print("right")
            

if __name__ == "__main__":
    app = gui_interface(300, 300)
    app.mainloop()