-- register a dummy function to prevent the integrity check from failing
function dummy()  end

function Class(string, string) end
function addModListener(table) end
function InitModEntityType(entityId) end
function InitModEvent(entityId) end
function ExtensionOf(entityId) end

vector3 = {}

SteamAPI = {}

IngameChatConsole = {}

l10n = {}
function l10n.get(string) end

ModLoader = {}
function ModLoader:registerPrefab(string) end

-- now assign the dummy function to all API functions that are not implemented
Animation = {}
Animation.getSpeed = function(int) end
Animation.setSpeed = function(int, speed)  end
Animation.getTime = function(int) end
Animation.setTime = function(int, time) end
Animation.getLength = function(int) end
Animation.setAutoPlay = function(int, bool) end
Animation.sampleTime = function(int, float) end
Animation.play = function(int) end
Animation.playQueued = function(int) end
Animation.stop = function(int) end

Animator = {}
Animator.enable = function(int, bool) end
Animator.setFloat = function(int, name, number1, number2, number3) end
Animator.setBool = function(int, name, bool) end
Animator.setInteger = function(int, name, integer) end
Animator.setTrigger = function(int, name) end
Animator.resetTrigger = function(int, name) end
Animator.getCurrentStateIsName = function(int, name, integer) end
Animator.setApplyRootMotion = function(int, bool) end
Animator.setRightHandIkPosition = function(int, vector3) end
Animator.setLeftHandIkPosition = function(int, vector3) end
Animator.setRightHandIkRotation = function(int, quaternion) end
Animator.setLeftHandIkRotation = function(int, quaternion) end
Animator.setRightHandIkPositionWeight = function(int, number) end
Animator.setLeftHandIkPositionWeight = function(int, number) end
Animator.setRightHandIkRotationWeight = function(int, number) end
Animator.setLeftHandIkRotationWeight = function(int, number) end
Animator.setRightFootIkPosition = function(int, vector3) end
Animator.setLeftFootIkPosition = function(int, vector3) end
Animator.setRightFootIkRotation = function(int, quaternion) end
Animator.setLeftFootIkRotation = function(int, quaternion) end
Animator.setRightFootIkPositionWeight = function(int, number) end
Animator.setLeftFootIkPositionWeight = function(int, number) end
Animator.setRightFootIkRotationWeight = function(int, number) end
Animator.setLeftFootIkRotationWeight = function(int, number) end
Animator.setOnAnimatorIKCallback = function(int, func) end

AudioSource = {}
AudioSource.play = function(int, bool) end
AudioSource.playDelayed = function(int, float) end
AudioSource.pause = function(int) end
AudioSource.setTimeAndPlay = function(int, float) end
AudioSource.getIsPlaying = function(int) end
AudioSource.getPlayTime = function(int) end
AudioSource.stop = function(int) end
AudioSource.setPitch = function(int, float) end
AudioSource.setVolume = function(int, float) end
AudioSource.getLength = function(int) end
AudioSource.setLowPass = function(int, float, float) end
AudioSource.setMinDistance = function(int, float) end
AudioSource.setSpatialBlend = function(int, float) end
AudioSource.setStereoPan = function(int, float) end