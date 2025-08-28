import { createWorld, addEntity, addComponent, addComponents, query } from 'bitecs'

// Define components
const Position = {
	x: [] as number[],
	y: [] as number[],
}
const Rotation = {
	radian: [] as number[],
}

const Scale = {
	x: [] as number[],
    y: [] as number[],
}

// Create a world
const world = createWorld()

// Add an entity to the world
const entity = addEntity(world)

// Add component to entity
addComponent(world, entity, Position)

// Set initial values for components
Position.x[entity] = 0
Position.y[entity] = 0
Rotation.radian[entity] = 0
Scale.x[entity] = 1;
Scale.y[entity] = 1;



// Define a system that moves entities with a Position component
const moveEntity = (world) => {
	for (const eid of query(world, [Position])) {
		Position.x[eid] += 1
		Position.y[eid] += 1
	}
}

// Run system in a loop
const mainLoop = () => {
	moveEntity(world)
	requestAnimationFrame(mainLoop)
}

mainLoop()