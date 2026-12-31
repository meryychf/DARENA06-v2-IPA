"""blender --background --python Blender/generate_assets.py   (run from project root)"""
import bpy, os

OUT = os.path.abspath("Assets/Resources/Models")
os.makedirs(OUT, exist_ok=True)
WHITE, BLACK, SKIN = (.85, .85, .85), (.01, .01, .012), (.55, .27, .15)
GREEN, RED, BLUE = (.02, .25, .05), (.25, .01, .01), (.02, .05, .3)
WOOD, YELLOW, GLASS = (.15, .05, .02), (1, .55, 0), (.05, .1, .15)


def mat(c):
    name = "m_%.2f_%.2f_%.2f" % c
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.diffuse_color = (*c, 1)
    m.use_nodes = True
    m.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (*c, 1)
    return m


def finish(o, c, parent, bevel):
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    o.data.materials.append(mat(c))
    if bevel:
        mod = o.modifiers.new("b", "BEVEL")
        mod.width, mod.segments = bevel, 2
    if parent:
        bpy.context.view_layer.update()
        o.parent = parent
        o.matrix_parent_inverse = parent.matrix_world.inverted()
    return o


# coordinates: x right, y back (front is -y), z up
def box(pos, size, c, parent=None, bevel=.03):
    bpy.ops.mesh.primitive_cube_add(size=1, location=pos)
    o = bpy.context.object
    o.scale = size
    return finish(o, c, parent, bevel)


def ball(pos, size, c, parent=None):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=8, radius=.5, location=pos)
    o = bpy.context.object
    o.scale = size
    bpy.ops.object.shade_smooth()
    return finish(o, c, parent, 0)


def cyl(pos, r, h, c, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cylinder_add(vertices=14, radius=r, depth=h, location=pos, rotation=rot)
    return finish(bpy.context.object, c, None, 0)


def pivot(name, pos):
    e = bpy.data.objects.new(name, None)
    bpy.context.collection.objects.link(e)
    e.location = pos
    return e


def fatih():
    box((0, 0, 1.15), (.46, .26, .62), WHITE, bevel=.09)
    box((0, -.135, 1.2), (.13, .01, .48), BLACK, bevel=0)
    ball((0, 0, 1.63), (.26, .27, .31), SKIN)
    ball((0, .01, 1.74), (.29, .30, .18), BLACK)
    box((0, -.17, 1.72), (.2, .13, .025), BLACK)
    box((0, -.145, 1.77), (.05, .012, .06), GREEN)
    box((0, -.125, 1.545), (.09, .02, .025), BLACK)
    for s in (-1, 1):
        for dx, dz, w, h in ((0, .028, .09, .008), (0, -.028, .09, .008), (-.045, 0, .008, .06), (.045, 0, .008, .06)):
            box((s * .065 + dx, -.14, 1.65 + dz), (w, .008, h), BLACK, bevel=0)
        side = "L" if s < 0 else "R"
        leg = pivot("Leg" + side, (s * .12, 0, .85))
        box((s * .12, 0, .46), (.18, .2, .8), BLACK, leg, .06)
        box((s * .12, -.05, .05), (.18, .31, .1), WHITE, leg, .04)
        arm = pivot("Arm" + side, (s * .31, 0, 1.43))
        box((s * .31, 0, 1.15), (.13, .15, .6), WHITE, arm, .05)
        ball((s * .31, 0, .82), (.09, .09, .12), SKIN, arm)


def sofa():
    box((0, 0, .25), (.9, 2.4, .3), RED, bevel=.08)
    box((.33, 0, .6), (.24, 2.4, .55), RED, bevel=.1)
    for y in (-1.13, 1.13):
        box((0, y, .48), (.9, .2, .3), RED, bevel=.08)
    for y in (-.68, 0, .68):
        box((-.08, y, .45), (.66, .64, .14), RED, bevel=.06)


def bed():
    box((0, 0, .22), (1.3, 2.2, .25), WOOD)
    box((0, 0, .42), (1.22, 2.1, .18), WHITE, bevel=.07)
    box((0, .32, .53), (1.26, 1.4, .06), BLUE)
    box((0, -.75, .56), (.8, .4, .14), WHITE, bevel=.06)
    box((0, -1.08, .6), (1.34, .08, .9), WOOD)


def table():
    box((0, 0, .42), (.8, 1.2, .06), WOOD)
    for x in (-.33, .33):
        for y in (-.53, .53):
            box((x, y, .2), (.07, .07, .4), WOOD)


def fridge():
    box((0, 0, .9), (.8, .7, 1.8), WHITE, bevel=.06)
    box((0, -.355, 1.25), (.79, .01, .02), BLACK, bevel=0)
    for z in (.9, 1.5):
        box((.3, -.38, z), (.03, .03, .35), BLACK)


def palm():
    cyl((0, 0, 1.9), .16, 3.8, WOOD)
    for x, y in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        box((x * .8, y * .8, 3.85), (1.6 if x else .4, 1.6 if y else .4, .08), GREEN)
    ball((0, 0, 3.9), (.6, .6, .5), GREEN)


def taxi():
    box((0, 0, .65), (1.8, 4, .6), YELLOW, bevel=.2)
    box((0, .2, 1.18), (1.62, 2.1, .52), GLASS, bevel=.25)
    box((0, .25, 1.47), (1.5, 1.4, .1), YELLOW)
    box((0, .25, 1.6), (.5, .2, .17), WHITE)
    for x in (-.85, .85):
        for y in (-1.3, 1.35):
            cyl((x, y, .36), .36, .26, BLACK, (0, 1.5708, 0))


for build in (fatih, sofa, bed, table, fridge, palm, taxi):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    build()
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, build.__name__ + ".fbx"),
                             object_types={"MESH", "EMPTY"}, use_mesh_modifiers=True,
                             apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True,
                             axis_forward="-Z", axis_up="Y")
    print("exported", build.__name__)
