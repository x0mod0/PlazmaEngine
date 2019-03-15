Plazma engine has it's objects divided into three categories:
1. Scenes
2. Entities
3. Components

1) Scenes:

Attributes:
+ Paused - while the game is paused, Renderers and Entities are not updated
+ Focused - if we have focus on the currently active scene
+ TimeActive - time the current scene is active, without the time being paused
+ TimeActiveRaw - time the current scene is active with the time being paused
+ OnEndOfBeforeUpdate - action that is executed after the method BeforeUpdate() has been finished. Called only one frame
+ OnEndOfUpdate - action that is called after the Update() method has been completed. Called only one frame
+ OnEndOfAfterUpdate - action that is called after the AfterUpdate() method has been completed. Called only one frame
+ OnEndOfFrame - action that is called once the current frame is finished
+ Entities - list of entites in the current scene
+ Renderers - list of renderers in the current scene
+ CheckCollision - instance with collection of functions, that keeps track and checks collisions between entities

Methods:
Add() - adds Entity/Renderer passed as an argument to the scene
Remove() - removes from the scene the passed Entity/Renderer as an argument

Overridable methods:
Begin() - called once the scene is set to current
End() - called just before the scene is replaced with another
BeforeUpdate() - called before updating the scene
Update() - main scene logic is placed here
AfterUpdate() - called after updating the scene
GainFocus() - called once the scene gains focus
LoseFocus() - called once the scene loses focus
BeforeRender() - called before the rendering occurs
Render() - renders the visible part of the screen
AfterRender() - called after the rendering occurs

2) Entities:

Attributes:
+ Active - if active, update methods are called
+ Visible - if visible, render methods are called
+ Collidable - if collidable, entity can interact with other entities that have an Collider attached
+ Depth - the depth of the entity. Negative numbers mean closer to the screen, while positive are farther away from the screen
+ Position - the current position of the entity inside the scene
+ StartPosition - readonly value that represents the initial position upon creation of the object
+ Scene - the reference to the scene this object is placed in
+ Collider - the reference to the collider attached to this entity (Hitbox, Grid, Circle or ColliderList)

Methods:
EnableTriggering() - if the entity has a collider and is collidable, this enables it to have multiple trigger states (OnTriggerEnter, OnTriggerStay,OnTriggerExit)
InsideCameraView() - tells whether the entity is inside the visible part of the currently set camera
RemoveSelf() - removes the entity from the scene
Add() - attaches the component passed as an argument to the entity
Remove() - removes the component passed as an argument from the entity (if exists)
Get() - returns the component of specified type

Overridable methods:
OnSceneBegin() - called once the scene starts
OnSceneEnd() - called once the scene ends
Addded() - called when the entity is added to the scene before Awake() method and before the scene Update methods
Removed() - called when the entity is removed from the scene before the Awake() method and begore the scene Update methods
Awake() - called after Added() and Removed() method, just before the scene Update methods. Useful when multiple entities need to detect each other before updating
Render() - used to render the instance to the screen
DebugRender() - called when debug mode is set to true. Useful for drawing gizmos. Draws even when the Visible is set to false.
BeforeUpdate() - called just before the Update() method is executed. Can be used to pre-calculate some game logic values before the actual update
Update() - usualy game logic is placed here
AfterUpdate() - called after the Update() method. Useful when calculations are needed after the update but before the end of the current frame
OnTriggerEnter() - occurs when colliding for the first frame with another collider
OnTriggerStay() - called every frame while the entity's collider is inside another collider
OnTriggerExit() - called when a previously establied collision is no more detected
OnBeginUpdateFirst() - delegate that is called before any BeginUpdate code
OnUpdateFirst() - delegate that is called before any Update code
OnAfterUpdateFirst() - delegate that is called before any AfterUpdate code

3) Component:

Attributes:
+ Entity - the parent Entity this component is attached to
+ Active - tells whether the component is active or not
+ Visible - tells whether the component is visible and renderable
+ Scene - the scene (if any) the parent entity is added to

Methods:
RemoveSelf() - removes self from the attached entity (if any)
SceneAs() - returns the scene as a specified type
EntityAs() - returns the parent entity as a speicified type

Overridable methods:
Added() - called once the component is added to the entity
Removed() - called once the component is removed from its entity
EntityAdded() - called once the parent entity is added to the scene
EntityRemoved() - called once the parent entity is removed from the scene
SceneEnd() - called when the current scene ends
EntityAwake() - called once the parent entity's Awake method is called
Update() - the component logic goes here
Render() - renders the component here
DebugRender() - usualy used to draw gizmos used for debuging. Called even though the component is not visible
