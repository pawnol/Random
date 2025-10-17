import random
import numpy as np
from enum import Enum

class Direction(Enum):
    UP = 0
    DOWN = 1
    LEFT = 2
    RIGHT = 3

class board():
    def __init__(self, width, height, cells_to_pop):
        self.width = width
        self.height = height
        self.initialize_board(cells_to_pop)

    def initialize_board(self, cells_to_pop):
        self.board = [[0 for i in range(self.width)] for i in range(self.height)]
        self.empty_cells = [(row, col) for row in range(self.height) for col in range(self.width)]
        self.populate_value(cells_to_pop)

    def populate_value(self, cells_to_pop):
        cell_cordinates = []
        for i in range(cells_to_pop):
            index = random.randint(0, len(self.empty_cells) - 1)
            cell_cordinates.append(self.empty_cells[index])
            self.empty_cells.pop(index)
        values = np.random.choice([2, 4], cells_to_pop, p=[0.9, 0.1])
        for cell_cordinate, value in zip(cell_cordinates, values):
            self.board[cell_cordinate[0]][cell_cordinate[1]] = value
    
    def push_up(self):
        for col in range(len(self.board[0])):
            for row in range(len(self.board)):
                if self.board[row][col] != 0:
                    new_cell = self.find_new_cell(Direction.UP, (row, col))
                    if ((row, col) != new_cell):
                        self.board[new_cell[0]][new_cell[1]] += self.board[row][col]
                        self.board[row][col] = 0
        self.update_empty_cells()
        self.populate_value(1)

    def push_down(self):
        pass

    def push_left(self):
        pass

    def push_right(self):
        pass

    def find_new_cell(self, direction, current_position: tuple):
        if direction == Direction.UP:
            next_position = (current_position[0] - 1, current_position[1])
        elif direction == Direction.DOWN:
            next_position = (current_position[0] + 1, current_position[1])
        elif direction == Direction.LEFT:
            next_position = (current_position[0], current_position[1] - 1)
        elif direction == Direction.RIGHT:
            next_position = (current_position[0], current_position[1] + 1)
        else:
            raise ValueError("Invalid direction")
        
        if (next_position[0] < 0 or next_position[0] >= self.width
            or next_position[1] < 0 or next_position[1] >= self.height):
            return current_position
        elif self.board[current_position[0]][current_position[1]] == self.board[next_position[0]][next_position[1]]:
            return next_position
        elif self.board[next_position[0]][next_position[1]] != 0:
            return current_position
        return self.find_new_cell(direction, next_position)

    def update_empty_cells(self):
        empty_cells = [(self.board.index(row), row.index(col)) for row in self.board for col in row if col == 0]
        self.empty_cells = empty_cells

    def __str__(self):
        output = ""
        for row in self.board:
            for cell in row:
                output += f"{cell} "
            output += "\n"
        return output
    
if __name__ == "__main__":
    sample = board(4, 4, 2)
    print(sample)
    sample.push_up()
    print(sample)